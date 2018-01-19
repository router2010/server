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
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class ReversalProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private ReversalResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        public ReversalProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new ReversalResponse();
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

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new ReversalRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorization.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    ServiceEntityResponse<AuthorizationReversalModel> serviceEntityResponse;
                    if (string.IsNullOrEmpty(baseRequestModel.PosRefno) && string.IsNullOrEmpty(baseRequestModel.AuthCode))
                    {
                        serviceEntityResponse = unitOfWork.TransactionRepository.GetAuthorizationByCardNoHashAndStanAndTerminalIdAndProcessingCode(cardData.Card.CARDNO_HASH, baseRequestModel.Stan, baseRequestModel.TerminalId, baseRequestModel.ProcessingCode);
                        authorization.CANCEL_TYPE = "A";
                    }
                    else
                    {
                        serviceEntityResponse = unitOfWork.TransactionRepository.GetAuthorizationByCardNoHashAndRRNAndAutCodeAndTerminalId(cardData.Card.CARDNO_HASH, baseRequestModel.PosRefno, baseRequestModel.AuthCode, baseRequestModel.TerminalId);
                        authorization.CANCEL_TYPE = "M";
                    }

                    if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    {
                        AUTHORIZATION mainAuthorization = serviceEntityResponse.EntityData.Transaction;
                        decimal totalAskedReversalAmount = Math.Abs(serviceEntityResponse.EntityData.SubTransactionList.Sum(r => r.TRANSACTION_AMOUNT.GetValueOrDefault())) + baseRequestModel.TransactionAmount.GetValueOrDefault();

                        authorization.ORG_OPERATION_CODE = mainAuthorization.OPERATION_CODE;
                        authorization.ORG_REQUEST_MTI = mainAuthorization.MTI;
                        authorization.ORG_STAN = mainAuthorization.STAN;
                        authorization.ORG_TRANSACTION_DATE = mainAuthorization.TRANSACTION_DATE;
                        authorization.ORG_ACQIRING_INSTITUTION_ID_CODE = mainAuthorization.ACQUIRER_INSTITION_ID_CODE;
                        string dateFormat = string.Format("{0}{1}{2}{3}{4}", mainAuthorization.TRANSACTION_DATE.ToString("MM"), mainAuthorization.TRANSACTION_DATE.ToString("dd"), mainAuthorization.TRANSACTION_DATE.ToString("HH"), mainAuthorization.TRANSACTION_DATE.ToString("mm"), mainAuthorization.TRANSACTION_DATE.ToString("ss"));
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

                        mainAuthorization.TRANSACTION_AMOUNT = Math.Abs(mainAuthorization.TRANSACTION_AMOUNT.GetValueOrDefault());
                        mainAuthorization.CANCEL_TYPE = authorization.CANCEL_TYPE;

                        if ((DateTime.Now - mainAuthorization.TRANSACTION_DATE).TotalHours > Convert.ToDouble(ConfigurationManager.AppSettings["ReversalTimeOutInHour"]))
                            authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_TRANSACTION;

                        if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            if (mainAuthorization.TRANSACTION_AMOUNT == totalAskedReversalAmount)
                            {
                                var reversalProcessor = ReversalProcessorGenerator.GetReversalProcessorGenerator((OperationsCode)mainAuthorization.OPERATION_CODE);
                                if (reversalProcessor != null)
                                {
                                    ReversalModel reversalModel = reversalProcessor.Processor(mainAuthorization, cardData);
                                    if (reversalModel != null)
                                    {
                                        _processorModel.Card = reversalModel.Card;
                                        _processorModel.Financialinfo = reversalModel.Financialinfo;
                                        _processorModel.CardStatusLog = reversalModel.CardStatusLog;
                                    }
                                }
                                else
                                    authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            }
                            else
                            {
                                if (authorization.CANCEL_TYPE == "A")
                                    authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                                else
                                    authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;
                            }
                        }
                        if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                            unitOfWork.TransactionRepository.UpdateAuthorization(mainAuthorization);
                    }
                    else
                        authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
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