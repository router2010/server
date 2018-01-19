using System;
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
    public class PaymentProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private PaymentResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        public decimal TotalFeeAmount { get; set; }

        public decimal TransactionAmount { get; set; }

        public PaymentProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new PaymentResponse();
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

            if (cardData.CURRENCY_CODE != baseRequestModel.CurrencyCode && baseRequestModel.SettlementAmount.HasValue)
                TransactionAmount = baseRequestModel.SettlementAmount.Value + Math.Abs(baseRequestModel.SettlementAmountFee.GetValueOrDefault());
            else
                TransactionAmount = baseRequestModel.TransactionAmount.GetValueOrDefault() + Math.Abs(baseRequestModel.TransactionAmountFee.GetValueOrDefault());

            _processorModel.AuthorizationStarne = CheckAuthorization(baseRequestModel, cardData);

            if (_processorModel.AuthorizationStarne != null) // TODO: If transaction is repeated return previous ISO Message to Main Processor.
                return _processorModel;

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new PaymentRequest()))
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

                if (TransactionAmount > cardData.Financialinfo.NETBALANCE)
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                // TODO: Must be calculate checksum before execute transaction.
                transaction.CURRENT_BALANCE = cardData.Financialinfo.NETBALANCE;
                cardData.Financialinfo.NETBALANCE -= TransactionAmount;
                _processorModel.Financialinfo = cardData.Financialinfo;
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            transaction.TRANSACTION_AMOUNT = baseRequestModel.TransactionAmount;

            return _processorModel;
        }

        public AUTHORIZATION_MONET CheckAuthorization(RequestModel baseRequestModel, CardDataDto cardDataDto)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<AuthorizationModel> serviceEntityResponse = unitOfWork.TransactionRepository.CheckAuthorization(cardDataDto.Card.CARDNO_HASH, baseRequestModel.TransactionAmount.Value, baseRequestModel.TerminalId, baseRequestModel.Stan, "0210", baseRequestModel.TransactionDate.Value);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    return serviceEntityResponse.EntityData.AuthorizationStarne;
            }
            return null;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}