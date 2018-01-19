using System;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.MessageModel;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class ReturnProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private ReturnResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        public ReturnProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new ReturnResponse();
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

            authorization.TRANSACTION_AMOUNT = baseRequestModel.TransactionAmount;

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new ReturnRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorization.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            if (cardData.MerchantCardtypePermission != null && cardData.MerchantCardtypePermission.REFUND != (int)REFUND.YES)
                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    ServiceEntityResponse<AuthorizationReversalModel> serviceEntityResponse = unitOfWork.TransactionRepository.GetAuthorizationByCardNoHashAndAuth(cardData.Card.CARDNO_HASH, baseRequestModel.AuthCode);
                    if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    {
                        AUTHORIZATION mainAuthorization = serviceEntityResponse.EntityData.Transaction;
                        decimal totalAskedReversalAmount = Math.Abs(serviceEntityResponse.EntityData.SubTransactionList.Sum(r => r.TRANSACTION_AMOUNT.GetValueOrDefault())) + baseRequestModel.TransactionAmount.GetValueOrDefault();

                        authorization.ORG_OPERATION_CODE = mainAuthorization.OPERATION_CODE;
                        authorization.ORG_REQUEST_MTI = mainAuthorization.MTI;
                        authorization.ORG_STAN = mainAuthorization.STAN;
                        authorization.ORG_TRANSACTION_DATE = mainAuthorization.TRANSACTION_DATE;
                        authorization.ORG_ACQIRING_INSTITUTION_ID_CODE = mainAuthorization.ACQUIRER_INSTITION_ID_CODE;
                        string dateFormat = string.Format("{0:MM}{1:dd}{2:HH}{3:mm}{4:ss}", mainAuthorization.TRANSACTION_DATE, mainAuthorization.TRANSACTION_DATE, mainAuthorization.TRANSACTION_DATE, mainAuthorization.TRANSACTION_DATE, mainAuthorization.TRANSACTION_DATE);
                        authorization.ORG_ISSUER_TRACE_DATA = string.Format("{0}{1}{2}{3}", mainAuthorization.MTI, mainAuthorization.STAN, dateFormat, "00000000000");
                        authorization.ORG_SPONSOR_ID = mainAuthorization.SPONSOR_ID;
                        authorization.REDEEM_BONUS = mainAuthorization.REDEEM_BONUS;
                        authorization.BONUS_BALANCE = mainAuthorization.BONUS_BALANCE;
                        authorization.CARDTYPE_BONUS_TYPE = mainAuthorization.CARDTYPE_BONUS_TYPE;
                        authorization.CARDTYPE_BONUS_RATE = mainAuthorization.CARDTYPE_BONUS_RATE;
                        authorization.MERCHANT_BONUS_TYPE = mainAuthorization.MERCHANT_BONUS_TYPE;
                        authorization.MERCHANT_BONUS_RATE = mainAuthorization.MERCHANT_BONUS_RATE;
                        authorization.CARD_PRODUCT_BONUS = mainAuthorization.CARD_PRODUCT_BONUS;
                        authorization.MERCHANT_BONUS = mainAuthorization.MERCHANT_BONUS;
                        authorization.AWARD_BONUS = mainAuthorization.AWARD_BONUS;
                        authorization.CARDPRODUCT_MERCHANT_CONTRIBUTION = mainAuthorization.CARDPRODUCT_MERCHANT_CONTRIBUTION;
                        authorization.CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION = mainAuthorization.CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION;
                        authorization.TOTAL_MERCHANT_CONTRIBUTION = mainAuthorization.TOTAL_MERCHANT_CONTRIBUTION;

                        if ((DateTime.Now - mainAuthorization.TRANSACTION_DATE).TotalHours > Convert.ToDouble(ConfigurationManager.AppSettings["ReturnTimeOutInHour"]))
                            authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_TRANSACTION;

                        if (mainAuthorization.TRANSACTION_AMOUNT < totalAskedReversalAmount)
                            authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;

                        if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            var returnProcessor = ReturnProcessorGenerator.GetReturnProcessorGenerator((OperationsCode)mainAuthorization.OPERATION_CODE);
                            if (returnProcessor != null)
                            {
                                ReturnModel returnModel = returnProcessor.Processor(authorization, mainAuthorization, cardData);
                                if (returnModel != null)
                                {
                                    _processorModel.Card = returnModel.Card;
                                    _processorModel.Financialinfo = returnModel.Financialinfo;
                                    _processorModel.CardStatusLog = returnModel.CardStatusLog;
                                }
                            }
                            else
                                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_TRANSACTION;
                        }
                    }
                    else
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_TRANSACTION;
                }
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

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