using System;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Extensions.Reflection;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model.NetworkModel;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Processors;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.NetworkProcessors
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
                    unitOfWork.TransactionRepository.InsertNetworkMessage(NetworkMessages);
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
                REQUEST_MTI = isoMessageContainer.Mti.ToString(),
                TX_HOST_DATE = DateTime.Now,
                TXDATE = DateTime.Now,
                TX_UTC_DATE = DateTime.UtcNow,
                REQUEST_ISO_MESSAGE = isoMessageContainer.RequestHexMessage,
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

        //private void KeyChange()
        //{
        //    if (RequestModel.NetworkManagementInformationCode == "171")
        //    {
        //        var useAttallaVariant = bool.Parse(ConfigurationManager.AppSettings["UseAtallaVariant"]);
        //        var serviceEntityResponseForIWKImport = new HsmOperations().IWKImport(RequestModel.AdditionalPrivateData2, useAttallaVariant);
        //        if (serviceEntityResponseForIWKImport.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
        //        {
        //            NetworkMessages.INTERNAL_RESPONSE_CODE = serviceEntityResponseForIWKImport.ResponseCode;
        //            Program.LogClass.AddLog(new LogMessage
        //            {
        //                Level = LogLevel.Error,
        //                Type = LogType.Task,
        //                Message = string.Format("Key:{0} Response Code: {1}", RequestModel.AdditionalPrivateData2, serviceEntityResponseForIWKImport.ResponseCode)
        //            });
        //            Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Key:{0} Response Code: {1}", RequestModel.AdditionalPrivateData2, serviceEntityResponseForIWKImport.ResponseCode));
        //        }
        //    }
        //}

        private void SetResponseMessage()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(NetworkMessages.INTERNAL_RESPONSE_CODE);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    NetworkMessages.RESPONSE_CODE = serviceEntityResponse.EntityData.RESPONSE_CODE;
                    NetworkMessages.INTERNAL_ERROR_MESSAGE = serviceEntityResponse.EntityData.INTERNAL_ERROR_MESSAGE;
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