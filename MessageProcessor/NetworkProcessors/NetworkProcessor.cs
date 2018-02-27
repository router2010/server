using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper.TLV;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.NetworkProcessors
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
        private bool _isLastResponseMessagePart;

        public NetworkProcessor()
        {
            _isoMsgContainerReflection = new IsoMsgContainerReflection();
            _networkMessageReflection = new NetworkMessageReflection();
            _commonReflection = new CommonReflection();
        }

        public byte[] Process(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg = null;
            try
            {
                FillNetworkMessageRequestForBeginning(isoMessageContainer);

                FillNetworkMessageResponseForBeginning(isoMessageContainer);

                FillRequestObjectFromIsoContainer(isoMessageContainer);

                InsertNetworkMessagesRequest();

                CheckTerminal();

                _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    GetResponseData();

                SetResponseMessage();

                NetworkMessagesResponse = _networkMessageReflection.FillNetworkMessageResponse(NetworkMessagesResponse, isoMessageContainer, ResponseModel, _isLastResponseMessagePart, out resMsg);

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

            return resMsg;
        }

        private void CheckTerminal()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                _terminal = unitOfWork.TerminalRepository.GetTerminalBySerialNo(RequestModel.DeviceDetail.SerialNo);
                if (_terminal == null)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NO_RECORD;
                else
                {
                    if (_terminal.STATUS != (int)Enums.Flag.ACTIVE)
                        NetworkMessagesResponse.INTERNAL_RESPONSE_CODE =
                            ResponseCodesInternal.TERMINAL_STATUS_NOT_ACTIVE;
                }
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
            if (!_isoMsgContainerReflection.TryToFillRequestObjectFromIsoContainer(isoMessageContainer,
                out RequestModel))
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
            int tmsoffset = 0, fulllPackageSize = 0, copySize = 0;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                responseDatas = unitOfWork.ResponseDataRepository.GetResponseDataByTerminalId(_terminal.TERMINAL_ID)
                    .ToList();
            }

            if (responseDatas.Any())
            {
                int RespMaxPackageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ResponseMaxPackageSize"]);
                byte[] data = new byte[RespMaxPackageSize];

                foreach (var responseData in responseDatas)
                {
                    dataArray.AddRange(responseData.DATA);
                }


                fulllPackageSize = dataArray.Count();

                tmsoffset = 0;

                if (fulllPackageSize > RespMaxPackageSize)
                {
                    copySize = RespMaxPackageSize;
                    _isLastResponseMessagePart = false;
                    ResponseModel.ProcessingCode = "900001";
                }
                else
                {
                    copySize = fulllPackageSize;
                    _isLastResponseMessagePart = true;
                    ResponseModel.ProcessingCode = "900000";
                }

                if (RequestModel.AdditionalPrivateData != null && RequestModel.AdditionalPrivateData.ObjectList != null)
                {
                    var tag09 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "09");

                    if (tag09 != null)
                    {
                        // DataLen = DataLength[0] << 8  2 | DataLength[1] << 8  1 | DataLength[2] << 8 * 0;
                        //int ValueOftag09 = Convert.ToInt32(MessageParserHelper.ByteArrayToHexString(tag09.Value,false));
                        int ValueOftag09 = tag09.Value[0] << 8 * 3 | tag09.Value[1] << 8 * 2 | tag09.Value[2] << 8 * 1 | tag09.Value[3] << 8 * 0;
                        tmsoffset = ValueOftag09 + RespMaxPackageSize; // ilk paketteki 999

                        copySize = fulllPackageSize - tmsoffset;

                        if (copySize > RespMaxPackageSize)
                        {
                            copySize = RespMaxPackageSize;
                            _isLastResponseMessagePart = false;
                            ResponseModel.ProcessingCode = "900001";
                        }
                        else
                        {
                            _isLastResponseMessagePart = true;
                            ResponseModel.ProcessingCode = "900000";
                        }
                    }
                }
               

                Array.Resize(ref data, copySize);
                Array.Copy(dataArray.ToArray(), tmsoffset, data, 0, copySize);

                PrepareField63(tmsoffset, fulllPackageSize, dataArray.ToArray());

                ResponseModel.PackageData = new byte[data.Count() + 2];
                Array.Copy(MessageParserHelper.Pack(data.Count().ToString().PadLeft(4, '0')), 0, ResponseModel.PackageData, 0, 2);
                Array.Copy(data.ToArray(), 0, ResponseModel.PackageData, 2, data.Count());
            }
        }

        private void PrepareField63(int offset, int PackageSize, byte[] DataArray)
        {
            List<byte> Field63 = new List<byte>();

            //Field63.Add(0x08); // Tag 08
            //Field63.Add(0x00); // Tag Len - 13 fixed
            //Field63.Add(0x0D); // Tag Len - 13 fixed
            Field63.Add(0x00); // Compression Type
            Field63.AddRange(MessageParserHelper.HexStringToByteArray(offset.ToString("X8"), false));
            Field63.AddRange(MessageParserHelper.HexStringToByteArray(PackageSize.ToString("X8"), false));
            Field63.AddRange(MessageParserHelper.CRCTremol(DataArray, 0, PackageSize));


            TLVObject tlvObject = new TLVObject("08", Field63.ToArray());
            ResponseModel.AdditionalPrivateData = new TLV();

            ResponseModel.AdditionalPrivateData.addTLVObject(tlvObject);

            //ResponseModel.AdditionalPrivateData = new byte[Field63.Count() + 2];
            //Array.Copy(MessageParserHelper.HexStringToByteArray(Field63.Count().ToString("X4"), false), 0, ResponseModel.AdditionalPrivateData, 0, 2);
            //Array.Copy(Field63.ToArray(), 0, ResponseModel.AdditionalPrivateData, 2, Field63.Count());
        }

        private void InsertNetworkMessagesRequest()
        {
            NetworkMessagesRequest =
                _networkMessageReflection.TryToFillNetworkMessageFromObject(RequestModel, NetworkMessagesRequest);

            NetworkMessagesRequest.INTERNAL_RESPONSE_CODE = _networkMessageReflection.ValidationErrorModel.IsValid
                ? ResponseCodesInternal.SUCCESSFUL
                : ResponseCodesInternal.SYSTEM_ERROR;

            var response = GetResponseCode(NetworkMessagesRequest.INTERNAL_RESPONSE_CODE);
            if (response != null)
            {
                NetworkMessagesRequest.RESPONSE_CODE = response.RESPONSE_CODE;
                NetworkMessagesRequest.INTERNAL_ERROR_MESSAGE =
                    response.RESPONSE_CODE == "00" ? "Successful" : response.INTERNAL_ERROR_MESSAGE;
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
                var responseCode =
                    unitOfWork.ResponseCodesRepository.GetResponseCodeByInternalResponseCode(NetworkMessagesResponse
                        .INTERNAL_RESPONSE_CODE);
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