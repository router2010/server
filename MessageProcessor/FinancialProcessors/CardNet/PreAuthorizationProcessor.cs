using System;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model.MessageModel;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class PreAuthorizationProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private PreAuthorizationResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        private double PreAuthorizationTimeOutInHour;

        public decimal TotalFeeAmount { get; set; }

        private decimal TransactionAmount { get; set; }

        public PreAuthorizationProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new PreAuthorizationResponse();
            _validationErrorModel = new ValidationErrorModel();

            _commonReflection = new CommonReflection();
            _validateRequestMessage = new ValidateRequestMessage();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION transaction, CardDataDto cardData)
        {
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (transaction == null)
                throw new NullReferenceException("transaction");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            if (cardData.CURRENCY_CODE != baseRequestModel.CurrencyCode && baseRequestModel.SettlementAmount.HasValue)
                TransactionAmount = baseRequestModel.SettlementAmount.Value + Math.Abs(baseRequestModel.SettlementAmountFee.GetValueOrDefault());
            else
                TransactionAmount = baseRequestModel.TransactionAmount.GetValueOrDefault() + Math.Abs(baseRequestModel.TransactionAmountFee.GetValueOrDefault());

            _processorModel.AuthorizationStarne = CheckAuthorization(baseRequestModel, cardData);

            if (_processorModel.AuthorizationStarne != null) // TODO: If transaction is repeated return previous ISO Message to Main Processor.
                return _processorModel;

            transaction.PREAUT_RELEASE_DATE = SetAuthoriaztionReleaseDate(baseRequestModel.AuthorizationLifeCycle);

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new PreAuthorizationRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    transaction.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    ServiceEntityResponse<MERCHANT_CATEGORY_CODE> serviceEntityResponse = unitOfWork.MerchantCategoryCodesRepository.GetMerchantCategoryCodesByCategoryCode(baseRequestModel.MerchantType);
                    if (serviceEntityResponse.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                        transaction.INTERNAL_RESPONSE_CODE = serviceEntityResponse.ResponseCode;
                }
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (TransactionAmount <= 0)
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (cardData.Financialinfo.NETBALANCE <= 0)
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (transaction.PREAUT_RELEASE_DATE.HasValue)
                {
                    if (baseRequestModel.NationalPointOfService.TerminalType == TerminalType.FuelMachine && baseRequestModel.MerchantType == ConfigurationManager.AppSettings["AFDMerchantCategoryCode"])
                        PreAuthorizationTimeOutInHour = Convert.ToInt32(ConfigurationManager.AppSettings["PreAuthorizationTimeOutForAutomatedFuelDispenseInHour"]);
                    else
                        PreAuthorizationTimeOutInHour = Convert.ToInt32(ConfigurationManager.AppSettings["PreAuthorizationTimeOutInHour"]);

                    if ((transaction.PREAUT_RELEASE_DATE.Value - DateTime.Now).TotalHours > PreAuthorizationTimeOutInHour)
                        transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNEXPECTED_DATE;
                }
                else
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_PREAUT_RELEASE_DATE;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (baseRequestModel.NationalPointOfService.TerminalType == TerminalType.FuelMachine &&
                    baseRequestModel.MerchantType == ConfigurationManager.AppSettings["AFDMerchantCategoryCode"])
                {
                    TransactionAmount *= int.Parse(ConfigurationManager.AppSettings["AFDRatio"]);
                }
                if (TransactionAmount > cardData.Financialinfo.NETBALANCE &&
                    !string.IsNullOrEmpty(baseRequestModel.StarId.ProcessingFlags) &&
                    baseRequestModel.StarId.ProcessingFlags.Trim() == MerchantPartialAmountApprovalCapability.Supported)
                {
                    TransactionAmount = cardData.Financialinfo.NETBALANCE;
                    _response.AdditionalAmount = new AdditionalAmount
                    {
                        AccountType = OperationCodeAccountType.DefaultAccount,
                        AmountType = AmountType.AuthorizedAmount,
                        AmountSign = ConfigurationManager.AppSettings["AmountSignForAdditionalAmount"],
                        CurrencyCode = cardData.CURRENCY_CODE,
                        Amount = cardData.Financialinfo.NETBALANCE
                    };
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.APPROVED_PARTIAL_AMOUNT;
                }
                else if (TransactionAmount > cardData.Financialinfo.NETBALANCE)
                {
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;
                }
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL || transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.APPROVED_PARTIAL_AMOUNT)
            {
                // TODO: Must be calculate checksum before execute transaction.
                transaction.CURRENT_BALANCE = cardData.Financialinfo.NETBALANCE;
                cardData.Financialinfo.NETBALANCE -= TransactionAmount;
                cardData.Financialinfo.PREAUTHORIZATION_BALANCE += TransactionAmount;
                _processorModel.Financialinfo = cardData.Financialinfo;
                _processorModel.AuthorizationExtra = new AUTHORIZATION_EXTRA
                {
                    AUTHORIZATION_TYPE = 1,
                    CARD_ID = cardData.Card.CARD_ID,
                    CARDNO_HASH = cardData.Card.CARDNO_HASH,
                    RET_REFNO = baseRequestModel.PosRefno,
                    REQUESTED_AMOUNT = TransactionAmount,
                    RELEASED_DATE = transaction.PREAUT_RELEASE_DATE,
                    COMPLETEDBY_REVERSAL = false,
                    COMPLETED = false
                };
            }

            #region Conditional PAN
            //  Required, if received in 010x message.
            _response.Pan = baseRequestModel.Pan;
            #endregion

            #region Conditional SettlementAmount & CardholderBillingAmount
            //Multi-Currency Field
            _response.SettlementAmount = baseRequestModel.SettlementAmount;
            _response.CardholderBillingAmount = baseRequestModel.CardholderBillingAmount;
            #endregion

            #region Conditional SettlementConversionRate & CardholderBillingConversionRate
            //Multi-Currency Field
            _response.SettlementConversionRate = baseRequestModel.SettlementConversionRate;
            _response.CardholderBillingConversionRate = baseRequestModel.CardholderBillingConversionRate;
            #endregion

            #region Optional ExpirationDate
            //May be returned, if received in the request, if the Card-Issuer Processor desires to have this field returned in a reversal.
            //YYMM
            _response.ExpirationDate = baseRequestModel.ExpirationDate;
            #endregion

            #region Conditional ConversionDate
            // Multi-Currency Field & Return if available. && MMDD
            _response.ConversionDate = baseRequestModel.ConversionDate;
            #endregion

            #region Conditional TransactionAmountFee
            //Optional for Issuers.
            //Must be same value in response as in request.
            _response.TransactionAmountFee = baseRequestModel.TransactionAmountFee;
            #endregion

            #region Conditional Track2
            //Required if received in 010x message.
            _response.Track2 = baseRequestModel.Track2;
            #endregion

            #region Conditional MerchantId & MerchantLocation
            _response.MerchantId = baseRequestModel.MerchantId;
            _response.MerchantLocation = baseRequestModel.MerchantLocation;
            #endregion

            #region Conditional Track1
            _response.Track1 = baseRequestModel.Track1;
            #endregion

            #region Optional MerchantName
            //May be returned, if received in the request, if the Card - Issuer Processor desires to have this field returned in a reversal.
            _response.MerchantName = baseRequestModel.MerchantName;
            #endregion

            #region Conditional SettlementCurrencyCode & CardholderBillingCurrencyCode
            //Multi-Currency Field
            _response.SettlementCurrencyCode = baseRequestModel.SettlementCurrencyCode;
            _response.CardholderBillingCurrencyCode = baseRequestModel.CardholderBillingCurrencyCode;
            #endregion

            #region Optional AcqirerTransportData
            //Required if in 010x message.
            _response.AcqirerTransportData = baseRequestModel.AcqirerTransportData;
            #endregion

            #region Mandatory
            _response.StarId = baseRequestModel.StarId;
            #endregion

            _response.CardIssuerIdCode = ConfigurationManager.AppSettings["CardIssuerIdCode"];

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            transaction.TRANSACTION_AMOUNT = baseRequestModel.TransactionAmount;

            return _processorModel;
        }

        public AUTHORIZATION_MONET CheckAuthorization(RequestModel baseRequestModel, CardDataDto cardDataDto)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<AuthorizationModel> serviceEntityResponse = unitOfWork.TransactionRepository.CheckAuthorization(cardDataDto.Card.CARDNO_HASH, baseRequestModel.TransactionAmount.Value, baseRequestModel.TerminalId, baseRequestModel.Stan, "0110", baseRequestModel.TransactionDate.Value);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    return serviceEntityResponse.EntityData.AuthorizationStarne;
            }
            return null;
        }

        private DateTime? SetAuthoriaztionReleaseDate(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3)
                return null;

            int indicator = int.Parse(value.Substring(0, 1));
            string actualInterval = value.Substring(1, 2);

            if (indicator == (int)LifeCycleIndicator.Day)
                return DateTime.Now.AddDays(Convert.ToDouble(actualInterval));
            if (indicator == (int)LifeCycleIndicator.Hours)
                return DateTime.Now.AddHours(Convert.ToDouble(actualInterval));
            if (indicator == (int)LifeCycleIndicator.Minutes)
                return DateTime.Now.AddMinutes(Convert.ToDouble(actualInterval));

            return null;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}