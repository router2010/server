using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Common.Email;
using Verisoft.CardixNET.TMS.Common.Sms;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.ResponseData.VTERM;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Extensions;
using Verisoft.CardixNET.TMS.Extensions.Reflection;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Helper.TLV;
using Verisoft.CardixNET.TMS.Model;
using Verisoft.CardixNET.TMS.Processors;
using Verisoft.CardixNET.TMS.Processors.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS.GeneralProcessors
{
    public class GeneralProcessor : IProcessor
    {
        private RequestModel RequestModel;
        private ResponseModel ResponseModel;

        private NETWORK_MESSAGES NetworkMessagesRequest;
        private NETWORK_MESSAGES NetworkMessagesResponse;

        private readonly IsoMsgContainerReflection _isoMsgContainerReflection;
        private readonly NetworkMessageReflection _networkMessageReflection;
        private readonly CommonReflection _commonReflection;

        private TERMINAL _terminal;

        private List<string> missingPDSTags = new List<string>();

        public GeneralProcessor()
        {
            _isoMsgContainerReflection = new IsoMsgContainerReflection();
            _networkMessageReflection = new NetworkMessageReflection();
            _commonReflection = new CommonReflection();
        }

        public ProcessorModel Process(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg = null;
            try
            {
                FillNetworkMessageRequestForBeginning(isoMessageContainer);

                FillRequestObjectFromIsoContainer(isoMessageContainer);

                InsertNetworkMessagesRequest();

                FillNetworkMessageResponseForBeginning(isoMessageContainer);


                // This below line must be under the operation
                _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                CheckTerminal();

                SetResponseMessage();


                NetworkMessagesResponse = _networkMessageReflection.FillNetworkMessageResponse(NetworkMessagesResponse, isoMessageContainer, ResponseModel, out resMsg);

                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    unitOfWork.NetworkMessageRepository.Add(NetworkMessagesResponse);
                    unitOfWork.Commit();
                }
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Processor Exception:{0}", ex)
                });

                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                resMsg = MessageParse.Helper.GetParserSimpleResponseMessage(isoMessageContainer.Mti, "SH", false);
            }

            return new ProcessorModel
            {
                ResponseMTI = NetworkMessagesResponse.MTI,
                ResponseModel = ResponseModel,
                ResponseData = resMsg
            };
        }


        private void CheckTerminal()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                _terminal = unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNo(RequestModel.TerminalId, RequestModel.DeviceDetail.SerialNo);
                //_terminal = unitOfWork.TerminalRepository.GetTerminalBySerialNo("FL3817901008");
                if (_terminal == null)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NO_RECORD;

                else if (_terminal.STATUS != (int)Enums.Flag.ACTIVE)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TERMINAL_STATUS_NOT_ACTIVE;
            }
        }
        private void FillNetworkMessageRequestForBeginning(IsoMsgContainer isoMessageContainer)
        {
            NetworkMessagesRequest = new NETWORK_MESSAGES
            {
                MTI = isoMessageContainer.Mti.ToString(),
                TX_HOST_DATE = DateTime.Now,
                TXDATE = DateTime.Now,
                TX_UTC_DATE = DateTime.UtcNow,
                ISO_MESSAGE = isoMessageContainer.RequestHexMessage,
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };
        }

        private void FillNetworkMessageResponseForBeginning(IsoMsgContainer isoMessageContainer)
        {
            NetworkMessagesResponse = new NETWORK_MESSAGES
            {
                MTI = isoMessageContainer.Mti.ToString(),
                RET_REFNO = Randomize.GetRandomRRN(),
                TX_HOST_DATE = DateTime.Now,
                TXDATE = DateTime.Now,
                TX_UTC_DATE = DateTime.UtcNow,
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };
        }

        private void FillRequestObjectFromIsoContainer(IsoMsgContainer isoMessageContainer)
        {
            if (!_isoMsgContainerReflection.TryToFillRequestObjectFromIsoContainer(isoMessageContainer, out RequestModel))
            {
                NetworkMessagesRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                NetworkMessagesRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                NetworkMessagesRequest.ERROR_MESSAGE = _isoMsgContainerReflection.ValidationErrorModel.JsonErrorMessage;
            }
        }

       
        private void InsertNetworkMessagesRequest()
        {
            NetworkMessagesRequest = _networkMessageReflection.TryToFillNetworkMessageFromObject(RequestModel, NetworkMessagesRequest);

            NetworkMessagesRequest.INTERNAL_RESPONSE_CODE = _networkMessageReflection.ValidationErrorModel.IsValid ? ResponseCodesInternal.SUCCESSFUL : ResponseCodesInternal.SYSTEM_ERROR;

            var response = GetResponseCode(NetworkMessagesRequest.INTERNAL_RESPONSE_CODE);
            if (response != null)
            {
                NetworkMessagesRequest.RESPONSE_CODE = response.RESPONSE_CODE;
                NetworkMessagesRequest.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
            }

            if (RequestModel != null && RequestModel.DeviceDetail != null)
                NetworkMessagesRequest.TERMINAL_SERIAL_NO = RequestModel.DeviceDetail.SerialNo;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.NetworkMessageRepository.Add(NetworkMessagesRequest);
                unitOfWork.Commit();
            }
        }

        private void SetResponseMessage()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                var responseCode = unitOfWork.ResponseCodesRepository.GetResponseCodeByInternalResponseCode(NetworkMessagesResponse.INTERNAL_RESPONSE_CODE);
                if (responseCode != null)
                {
                    NetworkMessagesResponse.RESPONSE_CODE = responseCode.RESPONSE_CODE;

                    string internalErrorMessage = string.Empty;

                    if (missingPDSTags.Any())
                    {
                        foreach (var missingPDSTag in missingPDSTags)
                        {
                            internalErrorMessage += string.Format(responseCode.INTERNAL_ERROR_MESSAGE + ", ", missingPDSTag);
                        }
                        internalErrorMessage = internalErrorMessage.Remove(internalErrorMessage.Length - 1);
                    }
                    else
                        internalErrorMessage = responseCode.INTERNAL_ERROR_MESSAGE;


                    NetworkMessagesResponse.INTERNAL_ERROR_MESSAGE = internalErrorMessage;
                }
            }

            NetworkMessagesResponse.STAN = RequestModel.Stan;
            NetworkMessagesResponse.PROCESSING_CODE = ResponseModel.ProcessingCode;
            NetworkMessagesResponse.TERMINAL_SERIAL_NO = ResponseModel.DeviceDetail.SerialNo;
            ResponseModel.ResponseCode = NetworkMessagesResponse.RESPONSE_CODE;
            ResponseModel.RetRefNo = NetworkMessagesResponse.RET_REFNO;

            if (_terminal != null)
                NetworkMessagesResponse.TERMINAL_CODE = _terminal.TERMINAL_CODE;
        }

       

      

        private RESPONSE_CODES GetResponseCode(string internalResponseCode)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                return unitOfWork.ResponseCodesRepository.GetResponseCodeByInternalResponseCode(internalResponseCode);
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}