using System;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.MessageModel;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class PurchaseProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private PurchaseResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        private decimal TransactionAmount { get; set; }

        private decimal TransactionBonusAmount { get; set; }

        public PurchaseProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new PurchaseResponse();
            _validationErrorModel = new ValidationErrorModel();

            _commonReflection = new CommonReflection();
            _validateRequestMessage = new ValidateRequestMessage();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION authorization, CardDataDto cardData)
        {
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (authorization == null)
                throw new NullReferenceException("authorization");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new PurchaseRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorization.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            PrepareTransactionAmountAndBonusAmount(baseRequestModel);

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (cardData.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE)
                {
                    if (cardData.MerchantCardtypePermission.USEPREPAIDACTIVE != (int)USEPREPAIDACTIVE.YES)
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;

                    if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL &&
                        TransactionAmount > cardData.Financialinfo.NETBALANCE)
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;
                }

                if (TransactionBonusAmount > 0)
                {
                    if (cardData.MerchantCardtypePermission.REDEEMBONUSACTIVE != (int)REDEEMBONUSACTIVE.ACTIVE)
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;

                    if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL &&
                        TransactionBonusAmount > cardData.Financialinfo.NETBONUS)
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;
                }
            }

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                // TODO: Must be calculate checksum before execute transaction.
                if (cardData.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE)
                    cardData.Financialinfo.NETBALANCE -= TransactionAmount;

                cardData.Financialinfo.NETBONUS -= TransactionBonusAmount;

                var bonusModel = new BonusCalculator().CalculateBonus(
                    transactionAmount: TransactionAmount,
                    cardProductBonusActive: cardData.Cardproduct.BONUSACTIVE,
                    cardProductBonusRate: cardData.Cardproduct.BONUSRATE,
                    cardProductBonusRateType: cardData.Cardproduct.BONUSRATE_TYPE,
                    cardProductMerchantContribution: cardData.Cardproduct.MERCHANT_CONTRIBUTION,
                    merchantCollectBonusActive: cardData.MerchantCardtypePermission.COLLECTBONUSACTIVE,
                    merchantBonusRate: cardData.MerchantCardtypePermission.ADDITIONALBONUSRATE,
                    merchantBonusRateType: cardData.MerchantCardtypePermission.BONUSRATE_TYPE,
                    cardProductPermissionMerchantContribution: cardData.MerchantCardtypePermission.MERCHANT_CONTRIBUTION
                );

                if (bonusModel != null)
                {
                    cardData.Financialinfo.NETBONUS += bonusModel.AwardBonus;

                    authorization.CARD_PRODUCT_BONUS = bonusModel.CardProductBonus;
                    authorization.MERCHANT_BONUS = bonusModel.MerchantBonus;
                    authorization.AWARD_BONUS = bonusModel.AwardBonus;

                    authorization.CARDPRODUCT_MERCHANT_CONTRIBUTION = bonusModel.CardProductMerchantContribution;
                    authorization.CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION = bonusModel.CardProductPermissionMerchantContribution;
                    authorization.TOTAL_MERCHANT_CONTRIBUTION = bonusModel.TotalMerchantContribution;
                }

                _processorModel.Financialinfo = cardData.Financialinfo;
            }

            authorization.REDEEM_BONUS = TransactionBonusAmount;
            authorization.BONUS_BALANCE = cardData.Financialinfo.NETBONUS;
            authorization.CARDTYPE_BONUS_TYPE = cardData.Cardproduct.BONUSRATE_TYPE;
            authorization.CARDTYPE_BONUS_RATE = cardData.Cardproduct.BONUSRATE;
            authorization.MERCHANT_BONUS_TYPE = cardData.MerchantCardtypePermission.BONUSRATE_TYPE;
            authorization.MERCHANT_BONUS_RATE = cardData.MerchantCardtypePermission.ADDITIONALBONUSRATE;

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            return _processorModel;
        }

        private void PrepareTransactionAmountAndBonusAmount(RequestModel baseRequestModel)
        {
            TransactionAmount = baseRequestModel.TransactionAmount.GetValueOrDefault();
            if (baseRequestModel.AdditionalPrivateData != null)
            {
                var redeemBonusTag = baseRequestModel.AdditionalPrivateData.Ltvs.FirstOrDefault(r => r.Tag == LtvTags.REDEEM_BONUS);
                if (redeemBonusTag != null)
                    TransactionBonusAmount = Convert.ToDecimal(redeemBonusTag.Value) / 100;
            }
            

            TransactionAmount = TransactionAmount - TransactionBonusAmount;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}