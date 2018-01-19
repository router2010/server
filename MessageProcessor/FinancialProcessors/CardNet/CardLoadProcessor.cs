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
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardTypeSpecifications;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class CardLoadProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private CardLoadResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        public CardLoadProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new CardLoadResponse();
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

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new CardLoadRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorization.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL &&
                baseRequestModel.TransactionAmount > 0 &&
                cardData.Cardproduct != null &&
                cardData.Cardproduct.PREPAIDACTIVE != (int)CARDTYPEPREPAID.ACTIVE)
                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL &&
                baseRequestModel.TransactionAmount > 0 &&
                cardData.MerchantCardtypePermission != null &&
                cardData.MerchantCardtypePermission.LOADPREPAIDACTIVE != (int)LOADPREPAIDACTIVE.YES)
                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                ISpecification<CardDataDto> validSpecification = new ValidCardTypePrepaidStatusSpecification();
                if (!validSpecification.IsSatisfiedBy(cardData))
                    authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_TRANSACTION;

                if (baseRequestModel.TransactionAmount.GetValueOrDefault() <= 0)
                    authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;
            }

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                // TODO: Must be calculate checksum before execute transaction.                
                cardData.Financialinfo.NETBALANCE += baseRequestModel.TransactionAmount.GetValueOrDefault();
                cardData.Financialinfo.TOTALLOADBALANCE += baseRequestModel.TransactionAmount.GetValueOrDefault();
                _processorModel.Financialinfo = cardData.Financialinfo;
                if (cardData.Card.STATUS == (short)CardStatus.DELIVERED)
                {
                    CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
                    {
                        CARD_ID = cardData.Card.CARD_ID,
                        SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                        INSERTDATE = DateTime.Now,
                        OLD_STATUS = cardData.Card.STATUS,
                        NEW_STATUS = (int)CardStatus.ACTIVE
                    };
                    cardData.Card.STATUS = (short)CardStatus.ACTIVE;
                    _processorModel.Card = cardData.Card;
                    _processorModel.CardStatusLog = cardStatusLog;
                }
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            authorization.REDEEM_BONUS = 0;
            authorization.CARD_PRODUCT_BONUS = 0;
            authorization.MERCHANT_BONUS = 0;
            authorization.AWARD_BONUS = 0;
            authorization.CARDPRODUCT_MERCHANT_CONTRIBUTION = 0;
            authorization.CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION = 0;
            authorization.TOTAL_MERCHANT_CONTRIBUTION = 0;
            authorization.BONUS_BALANCE = cardData.Financialinfo.NETBONUS;
            authorization.CARDTYPE_BONUS_TYPE = cardData.Cardproduct.BONUSRATE_TYPE;
            authorization.CARDTYPE_BONUS_RATE = cardData.Cardproduct.BONUSRATE;
            authorization.MERCHANT_BONUS_TYPE = cardData.MerchantCardtypePermission.BONUSRATE_TYPE;
            authorization.MERCHANT_BONUS_RATE = cardData.MerchantCardtypePermission.ADDITIONALBONUSRATE;

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            return _processorModel;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}