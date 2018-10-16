using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Common.Email;
using Verisoft.CardixNET.TMS.Common.Sms;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Extensions;
using Verisoft.CardixNET.TMS.Extensions.Reflection;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Helper.TLV;
using Verisoft.CardixNET.TMS.Model;
using Verisoft.CardixNET.TMS.Processors;
using Verisoft.CardixNET.TMS.Processors.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS.NetworkProcessors
{
    public class NetworkProcessor : IProcessor
    {
        private RequestModel RequestModel;
        private ResponseModel ResponseModel;

        private NETWORK_MESSAGES NetworkMessagesRequest;
        private NETWORK_MESSAGES NetworkMessagesResponse;

        private readonly IsoMsgContainerReflection _isoMsgContainerReflection;
        private readonly NetworkMessageReflection _networkMessageReflection;
        private readonly CommonReflection _commonReflection;

        private TERMINAL _terminal;

        public NetworkProcessor()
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

                CheckTerminal();

                SendEmail();

                SendSms();

                _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    GetResponseData();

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

                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                resMsg = MessageParserHelper.GetParserSimpleResponseMessage(isoMessageContainer.Mti, "SH", false);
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

        private void GetResponseData()
        {
            List<byte> dataArray = new List<byte>();
            List<RESPONSE_DATA> responseDatas = new List<RESPONSE_DATA>();
            int tmsoffset = 0, fullPackageSize = 0, copySize = 0;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                responseDatas = unitOfWork.ResponseDataRepository.GetResponseDataByTerminalId(_terminal.TERMINAL_ID).OrderBy(r => r.TABLE_TYPE_ID).ToList();
            }

            if (responseDatas.Any())
            {
                foreach (var responseData in responseDatas)
                {
                    dataArray.AddRange(responseData.DATA);
                }

                fullPackageSize = dataArray.Count;

                int ResponseMaxPackageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ResponseMaxPackageSize"]);
                byte[] data = new byte[ResponseMaxPackageSize];

                if (fullPackageSize > ResponseMaxPackageSize)
                {
                    copySize = ResponseMaxPackageSize;
                    ResponseModel.ProcessingCode = "900001";
                }
                else
                {
                    copySize = fullPackageSize;
                    ResponseModel.ProcessingCode = "900000";
                }

                if (RequestModel.AdditionalPrivateData != null && RequestModel.AdditionalPrivateData.ObjectList != null)
                {
                    var tag09 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "09");

                    if (tag09 != null)
                    {
                        int ValueOftag09 = tag09.Value[0] << 8 * 3 | tag09.Value[1] << 8 * 2 | tag09.Value[2] << 8 * 1 | tag09.Value[3] << 8 * 0;
                        tmsoffset = ValueOftag09 + ResponseMaxPackageSize; // ilk paketteki 999

                        copySize = fullPackageSize - tmsoffset;

                        if (copySize > ResponseMaxPackageSize)
                        {
                            copySize = ResponseMaxPackageSize;
                            ResponseModel.ProcessingCode = "900001";
                        }
                        else
                            ResponseModel.ProcessingCode = "900000";
                    }
                }

                Array.Resize(ref data, copySize);
                Array.Copy(dataArray.ToArray(), tmsoffset, data, 0, copySize);

                PrepareField63(tmsoffset, fullPackageSize, dataArray.ToArray());

                ResponseModel.PackageData = new byte[data.Count() + 2];
                Array.Copy(MessageParserHelper.Pack(data.Count().ToString().PadLeft(4, '0')), 0, ResponseModel.PackageData, 0, 2);
                Array.Copy(data.ToArray(), 0, ResponseModel.PackageData, 2, data.Count());
            }
        }

        private void PrepareField63(int offset, int packageSize, byte[] dataArray)
        {
            List<byte> field63 = new List<byte> { 0x00 }; // Compression Type

            field63.AddRange(MessageParserHelper.HexStringToByteArray(offset.ToString("X8"), false));
            field63.AddRange(MessageParserHelper.HexStringToByteArray(packageSize.ToString("X8"), false));
            field63.AddRange(MessageParserHelper.CRCTremol(dataArray, 0, packageSize));

            TLVObject tlvObject = new TLVObject("08", field63.ToArray());
            ResponseModel.AdditionalPrivateData = new TLV();
            ResponseModel.AdditionalPrivateData.addTLVObject(tlvObject);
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
                    NetworkMessagesResponse.INTERNAL_ERROR_MESSAGE = responseCode.INTERNAL_ERROR_MESSAGE;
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

        private void SendSms()
        {
            if(RequestModel.ProcessingCode != "029899" && RequestModel.ProcessingCode != "009899" &&
               RequestModel.ProcessingCode != "209899" && RequestModel.ProcessingCode != "229899")
                return;

            if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                new SmsOperations().PrepareSMS(RequestModel, _terminal);
        }

        private void SendEmail()
        {
            if (RequestModel.ProcessingCode != "929800" && RequestModel.ProcessingCode != "949800" &&
                RequestModel.ProcessingCode != "949899")
                return;

            if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                new EmailOperations().PrepareEmail(RequestModel, _terminal);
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