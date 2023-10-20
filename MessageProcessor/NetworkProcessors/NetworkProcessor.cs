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

        private List<string> missingPDSTags = new List<string>();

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

                CheckTag22(); // This operation must be done at the end of flow

                // This below line must be under the operation
                _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                {
                    switch (RequestModel.ProcessingCode)
                    {
                        case ProcessingCodes.PrmCertDownload:
                        case ProcessingCodes.PrmCertDownloadContinue:
                            GetResponseDataCertificates();
                            break;
                        case ProcessingCodes.PrmDownload:
                        case ProcessingCodes.PrmDownloadContinue:
                            _terminal.LAST_PARAMETER_DOWNLOAD = DateTime.Now;
                            _terminal.LASTUPDATEDATE = DateTime.Now;
                            UpdateTerminal(_terminal);
                            GetResponseDataFullParameter();
                            break;
                        case ProcessingCodes.PrmRemoteApplicationDownload:
                      //  case ProcessingCodes.PrmRemoteDownloadContinue:
                            GetResponseDataRemoteApplicationDownload();
                            break;
                        case ProcessingCodes.FlyLibActivation:
                            GetAndWriteResponseDataFlyLibActivation();
                            break;
                        default:
                            //throw new NotImplementedException($"This processing code is not implemented yet. Processing code : {RequestModel.ProcessingCode}");
                            break;
                    }
                }


                SetResponseMessage();

                // TODO : 0500 mesajları için ayrı bir processor yazılacak.
                if (isoMessageContainer.Mti.Class == Enums.IsoClass.Reconciliation)
                {
                    // We need to find a way to get rid of if blog below.
                    if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    {
                        
                            _terminal.LAST_EOD_DATE = DateTime.Now;
                            _terminal.LASTUPDATEDATE = DateTime.Now;
                            UpdateTerminal(_terminal);
                    }
                }

                NetworkMessagesResponse = _networkMessageReflection.FillNetworkMessageResponse(NetworkMessagesResponse, isoMessageContainer, ResponseModel, out resMsg);

                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    unitOfWork.NetworkMessageRepository.Add(NetworkMessagesResponse);
                    unitOfWork.Commit();
                }

                if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    TerminalStatusActivityDateUpdate();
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

        private void GetAndWriteResponseDataFlyLibActivation()
        {
            var flyLibData = new FLYLIB_ACTIVATION();

            flyLibData.TERMINAL_CODE = RequestModel.TerminalId;
            flyLibData.TERMINAL_SERIAL_NO = RequestModel.DeviceDetail.SerialNo;

            var tag24 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "24");
            if (tag24 != null)
                flyLibData.ANDROID_DEVICE_SERIAL_NO = MessageParse.Helper.HexStringToString(tag24.ValueStr).Trim();

            var tag25 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "25");
            if (tag25 != null)
                flyLibData.ANDROID_VERSION = MessageParse.Helper.HexStringToString(tag25.ValueStr).Trim();

            var tag26 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "26");
            if (tag26 != null)
                flyLibData.LIBRARY_VERSION = MessageParse.Helper.HexStringToString(tag26.ValueStr).Trim();

            var tag27 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "27");
            if (tag27 != null)
                flyLibData.ANDROID_DEVICE_MODEL = MessageParse.Helper.HexStringToString(tag27.ValueStr).Trim();

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                try
                {
                    unitOfWork.FlyLibActivationRepository.Add(flyLibData);
                    unitOfWork.Commit();
                }
                catch(System.Exception ex)
                {
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_MALFUNCTION;
                }
            }

        }

      /*  private bool CheckFlylib()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                _terminal = unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNo(RequestModel.TerminalId, RequestModel.DeviceDetail.SerialNo);
                if (_terminal == null)
                {
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NO_RECORD;
                    return false;
                }
                if(_terminal.)
                else if (_terminal.STATUS != (int)Enums.Flag.ACTIVE && _terminal.STATUS != (int)Enums.Flag.SETUP)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TERMINAL_STATUS_NOT_ACTIVE;
            }
        }*/
        private void CheckTerminal()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                _terminal = unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNo(RequestModel.TerminalId, RequestModel.DeviceDetail.SerialNo);
                if (_terminal == null)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NO_RECORD;

                else if (_terminal.STATUS != (int)Enums.Flag.ACTIVE && _terminal.STATUS != (int)Enums.Flag.SETUP)
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TERMINAL_STATUS_NOT_ACTIVE;
            }
        }

        private void TerminalStatusActivityDateUpdate()
        {
            if (RequestModel.ProcessingCode == ProcessingCodes.PrmRemoteApplicationDownloadComplete || RequestModel.ProcessingCode == ProcessingCodes.PrmDownloadComplete)
            {
                _terminal.STATUS = (int)Enums.Flag.ACTIVE;
                _terminal.LASTUPDATEDATE = DateTime.Now;
                _terminal.DATE_OF_INITIALIZATION = _terminal.DATE_OF_INITIALIZATION is null ? DateTime.Now: _terminal.DATE_OF_INITIALIZATION;
            }

            _terminal.LAST_ACTIVITY_DATE = DateTime.Now;
            _terminal.LASTUPDATEDATE = DateTime.Now;
            UpdateTerminal(_terminal);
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

        private void GetResponseDataRemoteApplicationDownload()
        {
            bool status = false;

            status = CheckApplicationVersion();

            if (status == false)
            {
                List<byte> dataArray = new List<byte>();
                int tmsoffset = 0, fullPackageSize = 0, copySize = 0;

                List<RESPONSE_DATA> responseDatas = GetApplicationResponse();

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
                      //  ResponseModel.ProcessingCode = ProcessingCodes.PrmRemoteDownloadContinue;
                    }
                    else
                    {
                        copySize = fullPackageSize;
                        ResponseModel.ProcessingCode = ProcessingCodes.PrmRemoteApplicationDownload;
                    }

                    if (RequestModel.AdditionalPrivateData != null && RequestModel.AdditionalPrivateData.ObjectList != null)
                    {
                        var tag09 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "09");


                        if (tag09 != null)
                        {
                            int ValueOftag09 = (tag09.Value[0] << 8 * 3) | (tag09.Value[1] << 8 * 2) | (tag09.Value[2] << 8 * 1) | (tag09.Value[3] << 8 * 0);
                            tmsoffset = ValueOftag09 + ResponseMaxPackageSize; // ilk paketteki 999

                            copySize = fullPackageSize - tmsoffset;

                            if (copySize > ResponseMaxPackageSize)
                            {
                                copySize = ResponseMaxPackageSize;
                              //  ResponseModel.ProcessingCode = ProcessingCodes.PrmRemoteDownloadContinue;
                            }
                            else
                                ResponseModel.ProcessingCode = ProcessingCodes.PrmRemoteApplicationDownload;
                        }
                        else
                        {
                            if (RequestModel.ProcessingCode != ProcessingCodes.PrmRemoteApplicationDownload) //First PACK do not Check TAG 09
                            {
                                NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_PDS_TAG;
                                missingPDSTags.Add("09");
                            }

                        }
                    }

                    Array.Resize(ref data, copySize);
                    Array.Copy(dataArray.ToArray(), tmsoffset, data, 0, copySize);

                    PrepareField63(tmsoffset, fullPackageSize, dataArray.ToArray());

                    ResponseModel.PackageData = new byte[data.Count() + 2];
                    Array.Copy(MessageParse.Helper.Pack(data.Count().ToString().PadLeft(4, '0')), 0, ResponseModel.PackageData, 0, 2);
                    Array.Copy(data.ToArray(), 0, ResponseModel.PackageData, 2, data.Count());
                }
                //else
                //{
                //    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_MALFUNCTION;
                //    var response = GetResponseCode(NetworkMessagesResponse.INTERNAL_RESPONSE_CODE);
                //    if (response != null)
                //    {
                //        NetworkMessagesResponse.RESPONSE_CODE = response.RESPONSE_CODE;
                //        NetworkMessagesResponse.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
                //    }

                //}
            }
        }
        private void UpdateTerminalVersionName()
        {
            TERMINAL _term;
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                _term = unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNo(RequestModel.TerminalId, RequestModel.DeviceDetail.SerialNo);

                if (_term != null)
                {
                    _term.POS_APPLICATION_VERSION = RequestModel.DeviceDetail.VersionNo;
                    UpdateTerminal(_term);
                }
            }
        }
        private void GetResponseDataFullParameter()
        {
            List<byte> dataArray = new List<byte>();
            int tmsoffset = 0, fullPackageSize = 0, copySize = 0;

            if (RequestModel.ProcessingCode == ProcessingCodes.PrmDownload)
            {
                using (IUnitOfWork unitOfWork = new UnitOfWork())
                {
                    ResponseDataVTermMapping.Extensions.DeleteResponseDataToResponseDataRepository(unitOfWork, Enums.TableType.VTERM, _terminal.TERMINAL_ID);
                    ResponseDataVTermMapping.Extensions.AddResponseDataVTERMToResponseDataRepository(unitOfWork, _terminal.TERMINAL_ID);
                    unitOfWork.Commit();
                }

                UpdateTerminalVersionName();
            }


            // PARSE TAG 0x07
            // TLVObject tlvObject = new TLVObject("07", "06 0001 00000001 0003 00000000 0004 00000001 0005 00000000 0006 00000001 0008 00000001");
            // TLVObject tlvObject = new TLVObject("07", "01 0001 00000001");
            // TLVObject tlvObject = new TLVObject("07", "00");
            // RequestModel.AdditionalPrivateData.ObjectList.Add(tlvObject);
            Dictionary<string, string> paramTableVersionPairs = new Dictionary<string, string>();
            var tag07 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "07");

            if (tag07 != null && tag07.ValueStr != "00")
            {
                int tableCount = int.Parse(tag07.ValueStr.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
                string onlyData = tag07.ValueStr.Remove(0, 2);
                int iterTemp = 0;
                for (int i = 0; i < tableCount; i++)
                {
                    paramTableVersionPairs.Add(onlyData.Substring(iterTemp, 4), onlyData.Substring(iterTemp + 4, 8));
                    iterTemp += 12;
                }
            }

            List<RESPONSE_DATA> responseDatas = GetResponseData();

            if (responseDatas.Any())
            {
                foreach (var responseData in responseDatas)
                {
                    if (paramTableVersionPairs.Count > 0) 
                    {
                        byte[] paramTableType = new byte[2];
                        Array.Copy(responseData.DATA, 0, paramTableType, 0, 2);
                        string paramTableTypeString = Encode.Utility.ByteArrayToHexString(paramTableType, false);

                        byte[] nameRefLen = new byte[2];
                        Array.Copy(responseData.DATA, 3, nameRefLen, 0, 2);
                        int nameRefLenInt = int.Parse(Encode.Utility.ByteArrayToHexString(nameRefLen, false), System.Globalization.NumberStyles.HexNumber);

                        byte[] tableVersion = new byte[4];
                        Array.Copy(responseData.DATA, 5 + nameRefLenInt, tableVersion, 0, 4);
                        string tableVersionString = Encode.Utility.ByteArrayToHexString(tableVersion, false);

                        if (paramTableTypeString == "0001" || !paramTableVersionPairs.ContainsKey(paramTableTypeString) || paramTableVersionPairs[paramTableTypeString] != tableVersionString)
                            dataArray.AddRange(responseData.DATA);
                    }
                    else
                        dataArray.AddRange(responseData.DATA);
                }

                fullPackageSize = dataArray.Count;

                int ResponseMaxPackageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ResponseMaxPackageSize"]);
                byte[] data = new byte[ResponseMaxPackageSize];

                if (fullPackageSize > ResponseMaxPackageSize)
                {
                    copySize = ResponseMaxPackageSize;
                    ResponseModel.ProcessingCode = ProcessingCodes.PrmDownloadContinue;
                }
                else
                {
                    copySize = fullPackageSize;
                    ResponseModel.ProcessingCode = ProcessingCodes.PrmDownload;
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
                            ResponseModel.ProcessingCode = ProcessingCodes.PrmDownloadContinue;
                        }
                        else
                            ResponseModel.ProcessingCode = ProcessingCodes.PrmDownload;
                    }
                    else
                    {
                        if (RequestModel.ProcessingCode != ProcessingCodes.PrmDownload)  //First PACK do not Check TAG 09
                        {
                            NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_PDS_TAG;
                            missingPDSTags.Add("09");
                        }

                    }
                }

                Array.Resize(ref data, copySize);
                Array.Copy(dataArray.ToArray(), tmsoffset, data, 0, copySize);

                PrepareField63(tmsoffset, fullPackageSize, dataArray.ToArray());

                ResponseModel.PackageData = new byte[data.Count() + 2];
                Array.Copy(MessageParse.Helper.Pack(data.Count().ToString().PadLeft(4, '0')), 0, ResponseModel.PackageData, 0, 2);
                Array.Copy(data.ToArray(), 0, ResponseModel.PackageData, 2, data.Count());
            }
            //else
            //{
            //    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_MALFUNCTION;
            //    var response = GetResponseCode(NetworkMessagesResponse.INTERNAL_RESPONSE_CODE);
            //    if (response != null)
            //    {
            //        NetworkMessagesResponse.RESPONSE_CODE = response.RESPONSE_CODE;
            //        NetworkMessagesResponse.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
            //    }
            //}
        }

        private void GetResponseDataCertificates()
        {
            bool status = false;
            var tag22 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "22");
            
            if (RequestModel.ProcessingCode == ProcessingCodes.PrmCertDownload)
            {
                if (tag22 == null)
                {
                    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_PDS_TAG;
                    missingPDSTags.Add("22");
                    return;
                }
                status = CheckCertificateVersions(MessageParse.Helper.HexStringToByteArray(tag22.ValueStr, false));
            }

            if (status == false)
            {
                List<byte> dataArray = new List<byte>();
                int tmsoffset = 0, fullPackageSize = 0, copySize = 0;

                List<RESPONSE_DATA> responseDatas = GetCertificationResponseData();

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
                        ResponseModel.ProcessingCode = ProcessingCodes.PrmCertDownloadContinue;
                    }
                    else
                    {
                        copySize = fullPackageSize;
                        ResponseModel.ProcessingCode = ProcessingCodes.PrmCertDownload;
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
                                ResponseModel.ProcessingCode = ProcessingCodes.PrmCertDownloadContinue;
                            }
                            else
                                ResponseModel.ProcessingCode = ProcessingCodes.PrmCertDownload;
                        }
                        else
                        {
                            if (RequestModel.ProcessingCode != ProcessingCodes.PrmCertDownload) //First PACK do not Check TAG 09
                            {
                                NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_PDS_TAG;
                                missingPDSTags.Add("09");
                            }

                        }
                    }

                    Array.Resize(ref data, copySize);
                    Array.Copy(dataArray.ToArray(), tmsoffset, data, 0, copySize);

                    PrepareField63(tmsoffset, fullPackageSize, dataArray.ToArray());

                    ResponseModel.PackageData = new byte[data.Count() + 2];
                    Array.Copy(MessageParse.Helper.Pack(data.Count().ToString().PadLeft(4, '0')), 0, ResponseModel.PackageData, 0, 2);
                    Array.Copy(data.ToArray(), 0, ResponseModel.PackageData, 2, data.Count());
                }
                //else
                //{
                //    NetworkMessagesResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_MALFUNCTION;
                //    var response = GetResponseCode(NetworkMessagesResponse.INTERNAL_RESPONSE_CODE);
                //    if (response != null)
                //    {
                //        NetworkMessagesResponse.RESPONSE_CODE = response.RESPONSE_CODE;
                //        NetworkMessagesResponse.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
                //    }
                //}
            }
        }

        private List<RESPONSE_DATA> GetResponseData()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                return unitOfWork.ResponseDataRepository.GetResponseDataByTerminalId(_terminal.TERMINAL_ID).OrderBy(r => r.TABLE_TYPE_ID).ToList();
            }
        }

        private List<RESPONSE_DATA> GetApplicationResponse()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                return unitOfWork.ResponseDataRepository.GetApplicationsResponseDate().ToList();
            }
        }

        private List<RESPONSE_DATA> GetCertificationResponseData()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                return unitOfWork.ResponseDataRepository.GetAllCertificatesResponseData().ToList();
            }
        }

        private bool CheckApplicationVersion()
        {
            using (IUnitOfWork unitOfWork = new UnitOfWork())
            {
                var app = unitOfWork.ApplicationRepository.GetLastApplicationByStatus((int)Enums.Flag.ACTIVE);
                if (app == null)
                    return false;
                if (!RequestModel.DeviceDetail.VersionNo.Equals(app.APPLICATION_VERSION.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase))
                    return false;
                else
                    return true;
            }
        }
        private bool CheckCertificateVersions(byte[] tag22str)
        {
            if (tag22str == null)
                return false;

            int j = 0;
            bool valid = true;
         
            UnitOfWork unitOfWork = new UnitOfWork();
            for (int i = 0; i < 3; i++)
            {
                TABLE_VERSIONS tblVersions = new TABLE_VERSIONS();

                byte[] arrayTbleID = new byte[2];
                byte[] arrayVersID = new byte[4];

                Array.Copy(tag22str, j, arrayTbleID, 0, 2);
                j += 2;
                Array.Copy(tag22str, j, arrayVersID, 0, 4);
                j += 4;

                var tableID = int.Parse(MessageParse.Helper.ByteArrayToHexString(arrayTbleID, false), System.Globalization.NumberStyles.HexNumber);
                var version = MessageParse.Helper.ByteArrayToHexString(arrayVersID, false);

          

                if (tableID == int.Parse(ParameterTableTypes.VCERTROOT.Value))
                    tblVersions = unitOfWork.TableVersionsRepository.FindByTableType((int)Enums.TableType.VCERTROOT);
                else if (tableID == int.Parse(ParameterTableTypes.VCERTCLIENT.Value))
                    tblVersions = unitOfWork.TableVersionsRepository.FindByTableType((int)Enums.TableType.VCERTCLIENT);
                else if (tableID == int.Parse(ParameterTableTypes.VCERTKEY.Value))
                    tblVersions = unitOfWork.TableVersionsRepository.FindByTableType((int)Enums.TableType.VCERTKEY);
                else
                    tblVersions = null;

               

                if (tblVersions != null)
                {
                   
                    if (!version.Equals(tblVersions.TABLE_VERSION, StringComparison.OrdinalIgnoreCase))
                    {
                        valid = false; // if false download certificates
                        break;
                    }
                }
            }

            unitOfWork.Dispose();


            return valid;
        }

        private void PrepareField63(int offset, int packageSize, byte[] dataArray)
        {
            List<byte> field63 = new List<byte> { 0x00 }; // Compression Type

            field63.AddRange(MessageParse.Helper.HexStringToByteArray(offset.ToString("X8"), false));
            field63.AddRange(MessageParse.Helper.HexStringToByteArray(packageSize.ToString("X8"), false));
            field63.AddRange(MessageParse.Helper.CRCTremol(dataArray, 0, packageSize));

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

        private void CheckTag22()
        {
            if (NetworkMessagesResponse.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
                return;

            if (RequestModel.ProcessingCode == ProcessingCodes.PrmDownload ||
            RequestModel.ProcessingCode == ProcessingCodes.PrmDownloadContinue ||
            RequestModel.ProcessingCode == ProcessingCodes.PrmDownloadComplete ||
            RequestModel.ProcessingCode == ProcessingCodes.PrmCertDownload ||
            RequestModel.ProcessingCode == ProcessingCodes.PrmCertDownloadContinue ||
            RequestModel.ProcessingCode == ProcessingCodes.PrmCertComplete ||
            RequestModel.ProcessingCode == ProcessingCodes.EndofDayNoMail)
                return;

            var tag22 = RequestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "22");

            if (tag22 == null || tag22.ValueStr == ParameterTableTypes.ConnectionType.Manual)
            {
                SendEmail();
                SendSms();
            }
        }

        private void SendSms()
        {
            if (RequestModel.ProcessingCode != ProcessingCodes.VoidReceiptCopy && RequestModel.ProcessingCode != ProcessingCodes.SaleReceiptCopy &&
                RequestModel.ProcessingCode != ProcessingCodes.RefundReceiptCopy && RequestModel.ProcessingCode != ProcessingCodes.OriginalVoidReceiptCopy)
                return;

            new SmsOperations().PrepareSMS(RequestModel, _terminal);
        }

        private void SendEmail()
        {
            if (RequestModel.ProcessingCode != ProcessingCodes.Summary && RequestModel.ProcessingCode != ProcessingCodes.EndOfDay &&
                RequestModel.ProcessingCode != ProcessingCodes.EndOfDayReceiptCopy)
                return;

            new EmailOperations().PrepareEmail(RequestModel, _terminal);
        }

        private RESPONSE_CODES GetResponseCode(string internalResponseCode)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                return unitOfWork.ResponseCodesRepository.GetResponseCodeByInternalResponseCode(internalResponseCode);
            }
        }

        private void UpdateTerminal(TERMINAL terminal)
        {
            if (terminal == null)
                return;

            using (IUnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.TerminalRepository.Update(terminal);
                unitOfWork.Commit();
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}