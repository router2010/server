using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.NetworkModel;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.NetworkProcessors
{
    public class NetworkProcessor : IProcessor
    {
        private RequestModel RequestModel;
        private NetworkMessageResponse ResponseModel;

        private NETWORK_MESSAGES NetworkMessages;

        private readonly IsoMsgContainerReflection _isoMsgContainerReflection;
        private readonly NetworkMessageReflection _networkMessageReflection;
        private readonly CommonReflection _commonReflection;

        public NetworkProcessor()
        {
            _isoMsgContainerReflection = new IsoMsgContainerReflection();
            _networkMessageReflection = new NetworkMessageReflection();
            _commonReflection = new CommonReflection();
        }

        public byte[] Process(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg;
            try
            {
                FillNetworkMessageForBeginning(isoMessageContainer);

                FillRequestObjectFromIsoContainer(isoMessageContainer);

                _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                NetworkMessages = _networkMessageReflection.TryToFillNetworkMessageFromObject(RequestModel, NetworkMessages);

                //if (NetworkMessages.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //{
                //    KeyChange();
                //}

                SetResponseMessage();

                NetworkMessages = _networkMessageReflection.FillNetworkMessageResponse(NetworkMessages, isoMessageContainer, ResponseModel, out resMsg);

                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    //unitOfWork.TransactionRepository.InsertNetworkMessage(NetworkMessages);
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

                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                resMsg = MessageParserHelper.GetParserSimpleResponseMessage(isoMessageContainer.Mti, "SH", "Parser Error", false);
            }
            return resMsg;
        }

        private void FillNetworkMessageForBeginning(IsoMsgContainer isoMessageContainer)
        {
            NetworkMessages = new NETWORK_MESSAGES
            {
                MTI = isoMessageContainer.Mti.ToString(),
                TX_HOST_DATE = DateTime.Now,
                TXDATE = DateTime.Now,
                TX_UTC_DATE = DateTime.UtcNow,
                ISO_MESSAGE = isoMessageContainer.RequestHexMessage,
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };
        }

        private void FillRequestObjectFromIsoContainer(IsoMsgContainer isoMessageContainer)
        {
            if (!_isoMsgContainerReflection.TryToFillRequestObjectFromIsoContainer(isoMessageContainer, out RequestModel))
            {
                NetworkMessages.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                NetworkMessages.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                NetworkMessages.ERROR_MESSAGE = _isoMsgContainerReflection.ValidationErrorModel.JsonErrorMessage;
            }
        }

        private void SetResponseMessage()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                var responseCode = unitOfWork.ResponseCodesRepository.GetResponseCodeByInternalResponseCode(NetworkMessages.INTERNAL_RESPONSE_CODE);
                if (responseCode != null)
                {
                    NetworkMessages.RESPONSE_CODE = responseCode.RESPONSE_CODE;
                    NetworkMessages.INTERNAL_ERROR_MESSAGE = responseCode.INTERNAL_ERROR_MESSAGE;
                    FillResponseModel();
                }
            }
        }

        private void FillResponseModel()
        {
            if (NetworkMessages != null)
            {
                ResponseModel.ResponseCode = NetworkMessages.RESPONSE_CODE;
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}