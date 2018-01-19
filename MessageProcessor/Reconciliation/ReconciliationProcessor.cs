using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation
{
    public class ReconciliationProcessor : IProcessor
    {
        private RequestModel RequestModel;
        private ResponseModel ResponseModel;
        private ProcessorModel ProcessorModel;

        private AUTHORIZATION_MONET AuthorizationMonetRequest;
        private AUTHORIZATION_MONET AuthorizationMonetResponse;

        private readonly IsoMsgContainerReflection _isoMsgContainerReflection;
        private readonly AuthorizationCardNetReflection _authorizationMonetReflection;
        private readonly CommonReflection _commonReflection;

        public List<int> GlobalMissingFieldList { get; set; }

        private short operationCode = 40;

        public ReconciliationProcessor()
        {
            AuthorizationMonetResponse = new AUTHORIZATION_MONET();

            _isoMsgContainerReflection = new IsoMsgContainerReflection();
            _authorizationMonetReflection = new AuthorizationCardNetReflection();
            _commonReflection = new CommonReflection();

            GlobalMissingFieldList = new List<int>();
        }

        public byte[] Process(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg;
            try
            {
                FillAuthorizationForBeginning(isoMessageContainer);

                GlobalMissingFieldList = FillRequestObjectFromIsoContainer(isoMessageContainer);

                SetOperationCode(isoMessageContainer);

                InsertAuthorizationMonetRequest(isoMessageContainer);

                if (AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CallProcessor();
                else
                    _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                if (GlobalMissingFieldList.Count > 0)
                    SetAdditionalResponseData(GlobalMissingFieldList);

                AuthorizationMonetResponse = _authorizationMonetReflection.TryToFillAuthorizationMonetFromObject(ResponseModel, AuthorizationMonetResponse);

                SetResponseMessage();

                resMsg = InsertAuthorizationMonetResponse(isoMessageContainer);
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Processor Exception:{0}", ex)
                });

                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                resMsg = MessageParserHelper.GetParserSimpleResponseMessage(isoMessageContainer.Mti, "SH", "Parser Error", false);
            }
            return resMsg;
        }

        private void FillAuthorizationForBeginning(IsoMsgContainer isoMessageContainer)
        {
            AuthorizationMonetRequest = new AUTHORIZATION_MONET
            {
                AUTHCODE = CommonExtensions.GetRandomAuthCode(),
                RET_REFNO = Randomize.GetRandomRRN(),
                TRANSACTION_HOST_DATE = DateTime.Now,
                TRANSACTION_UTC_DATE = DateTime.UtcNow,
                MTI = isoMessageContainer.Mti.ToString(),
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };

            AuthorizationMonetResponse = new AUTHORIZATION_MONET
            {
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };
        }

        private List<int> FillRequestObjectFromIsoContainer(IsoMsgContainer isoMessageContainer)
        {
            List<int> missingFieldList = new List<int>();
            if (!_isoMsgContainerReflection.TryToFillRequestObjectFromIsoContainer(isoMessageContainer, out RequestModel))
            {
                AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                AuthorizationMonetRequest.ERROR_MESSAGE = _isoMsgContainerReflection.ValidationErrorModel.JsonErrorMessage;
                foreach (ErrorModel errorModel in _isoMsgContainerReflection.ValidationErrorModel.ErrorList)
                {
                    missingFieldList.Add(errorModel.PropertyId.GetValueOrDefault());
                }
            }
            return missingFieldList;
        }

        private void InsertAuthorizationMonetRequest(IsoMsgContainer isoMessageContainer)
        {
            AuthorizationMonetRequest = _authorizationMonetReflection.TryToFillAuthorizationMonetFromObject(RequestModel, AuthorizationMonetRequest);

            if (!_authorizationMonetReflection.ValidationErrorModel.IsValid)
                AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
            else
                AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;

            AuthorizationMonetRequest = _authorizationMonetReflection.FillAuthorizationMonetRequest(AuthorizationMonetRequest, null, isoMessageContainer, RequestModel);
            AuthorizationMonetRequest.NETWORK_IDENTIFIER = GetNetworkIdentifier();

            var response = GetResponseCode(AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE);
            if (response != null)
            {
                AuthorizationMonetRequest.RESPONSE_CODE = response.RESPONSE_CODE;
                AuthorizationMonetRequest.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
            }

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.TransactionRepository.InsertAuthorizationMonet(AuthorizationMonetRequest);
            }

            AuthorizationMonetResponse.PROCESSING_CODE = AuthorizationMonetRequest.PROCESSING_CODE;
            AuthorizationMonetResponse.RET_REFNO = AuthorizationMonetRequest.RET_REFNO;
            AuthorizationMonetResponse.AUTHCODE = AuthorizationMonetRequest.AUTHCODE;
            AuthorizationMonetResponse.STAN = AuthorizationMonetRequest.STAN;
            AuthorizationMonetResponse.TRANSACTION_HOST_DATE = AuthorizationMonetRequest.TRANSACTION_HOST_DATE;
            AuthorizationMonetResponse.TRANSACTION_UTC_DATE = AuthorizationMonetRequest.TRANSACTION_UTC_DATE;
            AuthorizationMonetResponse.TRANSACTION_DATE = AuthorizationMonetRequest.TRANSACTION_DATE;
            AuthorizationMonetResponse.NETWORK_IDENTIFIER = AuthorizationMonetRequest.NETWORK_IDENTIFIER;
        }

        private byte[] InsertAuthorizationMonetResponse(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg;
            AuthorizationMonetResponse = _authorizationMonetReflection.FillAuthorizationMonetResponse(AuthorizationMonetResponse, null, isoMessageContainer, ResponseModel, out resMsg);

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.TransactionRepository.FullAuthorization(AuthorizationMonetResponse, ProcessorModel);
            }

            return resMsg;
        }

        private string GetNetworkIdentifier()
        {
            return "C";
        }

        private RESPONSE_CODES GetResponseCode(string internalResponseCode)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(internalResponseCode);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    return serviceEntityResponse.EntityData;
                }
            }
            return null;
        }

        private void SetOperationCode(IsoMsgContainer isoMessageContainer)
        {
            switch (isoMessageContainer.Mti.Class)
            {
                case IsoClass.Reconciliation:
                    switch (RequestModel.ProcessingCode)
                    {
                        case ProcessingCode.BATCH_SETTLEMENT:
                            operationCode = (short)OperationsCode.BATCH_SETTLEMENT;
                            break;
                    }
                    break;
            }
        }

        private void CallProcessor()
        {
            using (IGenerateProcessor processorDecider = FactoryPattern.ProcessorGenerator.GetProcessor(operationCode))
            {
                if (processorDecider == null)
                    return;

                ProcessorModel = processorDecider.Processor(RequestModel, AuthorizationMonetResponse);
                _commonReflection.TryToMainFillObject(ProcessorModel.ResponseObject, out ResponseModel);
                if (ProcessorModel.ValidationErrorModel != null && ProcessorModel.ValidationErrorModel.ErrorList.Count > 0)
                {
                    AuthorizationMonetResponse.ERROR_MESSAGE = ProcessorModel.ValidationErrorModel.JsonErrorMessage;
                    foreach (ErrorModel errorModel in ProcessorModel.ValidationErrorModel.ErrorList)
                    {
                        if (GlobalMissingFieldList.All(r => r != errorModel.PropertyId.GetValueOrDefault()))
                        {
                            GlobalMissingFieldList.Add(errorModel.PropertyId.GetValueOrDefault());
                        }
                    }
                }
            }
        }

        private void SetResponseMessage()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(AuthorizationMonetResponse.INTERNAL_RESPONSE_CODE);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    AuthorizationMonetResponse.RESPONSE_CODE = serviceEntityResponse.EntityData.RESPONSE_CODE;
                    AuthorizationMonetResponse.INTERNAL_ERROR_MESSAGE = serviceEntityResponse.EntityData.INTERNAL_ERROR_MESSAGE;
                }
            }
            ResponseModel.ResponseCode = AuthorizationMonetResponse.RESPONSE_CODE;
        }

        private void SetAdditionalResponseData(List<int> errorList)
        {
            foreach (int missingField in errorList)
            {
                ResponseModel.AdditionalResponseData += string.Format("{0},", missingField);
            }
            ResponseModel.AdditionalResponseData = ResponseModel.AdditionalResponseData.Substring(0, ResponseModel.AdditionalResponseData.Length - 1);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}