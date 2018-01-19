using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Hsm.HsmProcessors
{
    public class HsmProcessor : IHsmProcessor, IDisposable
    {
        public HsmProcessor(int enigmaMainKeyId)
        {
            using (var unitOfWork = new UnitOfWork())
            {
                var serviceEntityResponseForActiveHsmparam = unitOfWork.HsmEnigmaRepository.GetActiveHsmParam();

                ActiveHsmParam = serviceEntityResponseForActiveHsmparam.EntityData;

                var serviceEntityResponseForEnigmaKeyList = unitOfWork.HsmEnigmaRepository.GetEnigmaKeyList(enigmaMainKeyId);

                EnigmaList = serviceEntityResponseForEnigmaKeyList.EntityDataList;

                var serviceEntityResponseForEnigmaDefultKeyList = unitOfWork.HsmEnigmaRepository.GetEnigmaDefaultKeyList();

                EnigmaDefaultKeyList = serviceEntityResponseForEnigmaDefultKeyList.EntityDataList;
            }
        }

        public HsmProcessor()
        {
            using (var unitOfWork = new UnitOfWork())
            {
                var serviceEntityResponseForActiveHsmparam = unitOfWork.HsmEnigmaRepository.GetActiveHsmParam();

                ActiveHsmParam = serviceEntityResponseForActiveHsmparam.EntityData;

                var serviceEntityResponseForEnigmaDefultKeyList = unitOfWork.HsmEnigmaRepository.GetEnigmaDefaultKeyList();

                EnigmaDefaultKeyList = serviceEntityResponseForEnigmaDefultKeyList.EntityDataList;
            }
        }

        private List<ENIGMA> EnigmaList { get; set; }
        private List<ENIGMA_DEFAULT_KEYS> EnigmaDefaultKeyList { get; set; }
        private HSMPARAM ActiveHsmParam { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public ServiceEntityResponse<HsmResponses> PinVerify(string pinBlock, string pan, string pvv)
        {
            var serviceEntityResponseForPinVerify = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pinBlockKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
            if (pinBlockKeyEnigma == null)
            {
                serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForPinVerify;
            }

            var pinBlockKey = pinBlockKeyEnigma.DOUBLEKEYLMK;

            var PvkEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.PVK);
            if (PvkEnigma == null)
            {
                serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PVK_KEYS_NOT_FOUND;
                return serviceEntityResponseForPinVerify;
            }
            var pvk = PvkEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyAnInterchangeRequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyAnInterchangeResponseCommand;
            var pinBlockFormatCode = ConfigurationManager.AppSettings["PinBlockFormatCode"];
            var accountNumber = pan.Substring(pan.Length - 13, 12);
            var pvki = pvv.Substring(0, 1);
            var pvvPure = pvv.Substring(1, 4);

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, pinBlockKey, pvk, pinBlock, pinBlockFormatCode, accountNumber, pvki, pvvPure).GetBytesArrayinUtf8();
           
            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.VerifyAnInterchangePin.NoError:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForPinVerify.ResponseMessage = "PIN verification successfull";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.PinVerificationFailure:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PIN_VERIFICATION_FAILURE;
                        serviceEntityResponseForPinVerify.ResponseMessage = "PIN verification failure";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.ZPKParityError:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.ZPK_PARITY_ERROR;
                        serviceEntityResponseForPinVerify.ResponseMessage = "ZPK parity error";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.PVKParityError:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PVK_PARITY_ERROR;
                        serviceEntityResponseForPinVerify.ResponseMessage = "PVK parity error";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.PVKNotDoubleLength:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PVK_NOT_DOUBLE_LENGTH;
                        serviceEntityResponseForPinVerify.ResponseMessage = "PVK not double length";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.CommandDisabled:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForPinVerify.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForPinVerify.ResponseMessage = "PIN Block format has been disabled";
                        break;
                    default:
                        serviceEntityResponseForPinVerify.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForPinVerify.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                serviceEntityResponseForPinVerify.ResponseCode = responseMessage.ResponseCode;
                serviceEntityResponseForPinVerify.ResponseMessage = responseMessage.ResponseMessage;
            }

            return serviceEntityResponseForPinVerify;
        }

        public ServiceEntityResponse<HsmResponses> GenerateRandomPin(string pan)
        {
            var serviceEntityResponseForGenerateRandomPin = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.GenerateRandomPinRequestCommand;
            const string hsmResponseCommand = HsmCommand.GenerateRandomPinResponseCommand;
            var accountNumber = pan.Substring(pan.Length - 13, 12);
            var pinLength = ConfigurationManager.AppSettings["PinLength"];

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, accountNumber, pinLength).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {

                    case HsmResponseCodes.GenerateRandomPin.NoError:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForGenerateRandomPin.EntityData.EPinLmk = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 5);
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = "Random Pin Generation successfull";
                        break;
                    case HsmResponseCodes.GenerateRandomPin.CommandDisabled:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.GenerateRandomPin.PinLengthMismatch:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.PIN_LENGTH_MISMATCH;
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = "Pin Length Mismatch";
                        break;
                    default:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForGenerateRandomPin.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForGenerateRandomPin.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForGenerateRandomPin;
        }

        public ServiceEntityResponse<HsmResponses> TranslatePinZpktoLmk(byte[] pinBlock, string pan)
        {
            var serviceEntityResponseForTranslatePinZpKtoLmk = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pinBlockKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
            if (pinBlockKeyEnigma == null)
            {
                serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForTranslatePinZpKtoLmk;
            }
            var pinBlockKey = pinBlockKeyEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.TranslatePiNfromZpKtoLmkRequestCommand;
            const string hsmResponseCommand = HsmCommand.TranslatePiNfromZpKtoLmkResponseCommand;
            var pinBlockFormatCode = ConfigurationManager.AppSettings["PinBlockFormatCode"];
            var accountNumber = pan.Substring(pan.Length - 13, 12);

            var responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                .Concat(pinBlockKey.GetBytesArrayinUtf8())
                .Concat(pinBlock)
                .Concat(pinBlockFormatCode.GetBytesArrayinUtf8())
                .Concat(accountNumber.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.TranslatePinzpklmk.NoError:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = "No Error";
                        serviceEntityResponseForTranslatePinZpKtoLmk.EntityData.EPinLmk = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 5);
                        break;
                    case HsmResponseCodes.TranslatePinzpklmk.ZPKParityError:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.ZPK_PARITY_ERROR;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = "ZPK parity error";
                        break;
                    case HsmResponseCodes.TranslatePinzpklmk.CommandDisabled:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.TranslatePinzpklmk.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = "PIN Block format has been disabled";
                        break;
                    default:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForTranslatePinZpKtoLmk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForTranslatePinZpKtoLmk;
        }

        public ServiceEntityResponse<HsmResponses> TranslatePinLmktoZpk(string pan, string epinLmk)
        {
            var serviceEntityResponseForTranslatePinLmktoZpk = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pinBlockKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
            if (pinBlockKeyEnigma == null)
            {
                serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForTranslatePinLmktoZpk;
            }

            var pinBlockKey = pinBlockKeyEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.TranslatePiNfromLmktoZpkRequestCommand;
            const string hsmResponseCommand = HsmCommand.TranslatePiNfromLmktoZpkResponseCommand;
            var pinBlockFormatCode = ConfigurationManager.AppSettings["PinBlockFormatCode"];
            var accountNumber = pan.Substring(pan.Length - 13, 12);

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, pinBlockKey, pinBlockFormatCode, accountNumber, epinLmk).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.TranslatePinlmkzpk.NoError:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = "No Error";
                        serviceEntityResponseForTranslatePinLmktoZpk.EntityData.PinBlock = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 16);
                        break;
                    case HsmResponseCodes.TranslatePinlmkzpk.ZPKParityError:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.ZPK_PARITY_ERROR;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = "ZPK parity error";
                        break;
                    case HsmResponseCodes.TranslatePinlmkzpk.CommandDisabled:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.TranslatePinlmkzpk.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = "PIN Block format has been disabled";
                        break;
                    default:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForTranslatePinLmktoZpk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForTranslatePinLmktoZpk;
        }

        public ServiceEntityResponse<HsmResponses> TranslatePinTpktoLmk(byte[] pinBlock, string pan)
        {
            var serviceEntityResponseForTranslatePinTpKtoLmk = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pinBlockKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
            if (pinBlockKeyEnigma == null)
            {
                serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForTranslatePinTpKtoLmk;
            }

            var pinBlockKey = pinBlockKeyEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.TranslatePiNfromTpKtoLmkRequestCommand;
            const string hsmResponseCommand = HsmCommand.TranslatePiNfromTpKtoLmkRequestCommand;
            var pinBlockFormatCode = ConfigurationManager.AppSettings["PinBlockFormatCode"];
            var accountNumber = pan.Substring(pan.Length - 13, 12);

            var responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                .Concat(pinBlockKey.GetBytesArrayinUtf8())
                .Concat(pinBlock)
                .Concat(pinBlockFormatCode.GetBytesArrayinUtf8())
                .Concat(accountNumber.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.TranslatePintpklmk.NoError:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = "No Error";
                        serviceEntityResponseForTranslatePinTpKtoLmk.EntityData.EPinLmk = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 5);
                        break;
                    case HsmResponseCodes.TranslatePintpklmk.TPKParityError:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.TPK_PARITY_ERROR;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = "TPK parity error";
                        break;
                    case HsmResponseCodes.TranslatePintpklmk.CommandDisabled:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.TranslatePintpklmk.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = "PIN Block format has been disabled";
                        break;
                    default:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForTranslatePinTpKtoLmk.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForTranslatePinTpKtoLmk;
        }

        public ServiceEntityResponse<HsmResponses> PinChangeWithCurrentPinBlock(byte[] currentPinBlock, string pan, string currentPvv, byte[] newPinblock)
        {
            var serviceEntityResponseForPinChange = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pinBlockKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
            if (pinBlockKeyEnigma == null)
            {
                serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForPinChange;
            }

            var pinBlockKey = pinBlockKeyEnigma.DOUBLEKEYLMK;

            var pvkEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.PVK);
            if (pvkEnigma == null)
            {
                serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PVK_KEYS_NOT_FOUND;
                return serviceEntityResponseForPinChange;
            }

            var pvk = pvkEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyAndGenerateAvisapvvRequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyAndGenerateAvisapvvResponseCommand;
            var keyType = ConfigurationManager.AppSettings["KeyTypeZPKUnderLMK0607"];
            //var keyType = ConfigurationManager.AppSettings["KeyTypeTPKUnderLMK1415"];
            var pinBlockFormatCode = ConfigurationManager.AppSettings["PinBlockFormatCode"];
            var accountNumber = pan.Substring(pan.Length - 13, 12);
            var pvki = currentPvv.Substring(0, 1);
            var pvvCurrent = currentPvv.Substring(1, 4);

            var responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                .Concat(keyType.GetBytesArrayinUtf8())
                .Concat(pinBlockKey.GetBytesArrayinUtf8())
                .Concat(pvk.GetBytesArrayinUtf8())
                .Concat(currentPinBlock)
                .Concat(pinBlockFormatCode.GetBytesArrayinUtf8())
                .Concat(accountNumber.GetBytesArrayinUtf8())
                .Concat(pvki.GetBytesArrayinUtf8())
                .Concat(pvvCurrent.GetBytesArrayinUtf8())
                .Concat(newPinblock).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.NoError:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForPinChange.ResponseMessage = "No Error";
                        serviceEntityResponseForPinChange.EntityData.Pvv = pvki + Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 4);
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PinVerificationFailure:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_VERIFICATION_FAILURE;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN verification failure";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PinBlockKeyParityError:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PINBLOCK_KEY_PARITY_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN Block Key parity error";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PVKParityError:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PVK_PARITY_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = "PVK parity error";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PVKNotDoubleLength:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PVK_NOT_DOUBLE_LENGTH;
                        serviceEntityResponseForPinChange.ResponseMessage = "PVK not double length";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.CommandDisabled:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForPinChange.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN Block format has been disabled";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PinLengthMismatch:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_LENGTH_MISMATCH;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN length mismatch";
                        break;
                    case HsmResponseCodes.VerifyAndGenerateAvisapvv.PiNexistsineitherglobalorlocalExcludedPinTable:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_EXISTS_IN_EITHER_GLOBAL_OR_LOCAL_EXCLUDED_PIN_TABLE;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN exists in either global or local Excluded PIN Table";
                        break;
                    default:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForPinChange;
        }

        public ServiceEntityResponse<HsmResponses> PinChangeWithoutCurrentPinBlock(string pan, string pvki, string ePinLmk)
        {
            var serviceEntityResponseForPinChange = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var pvkEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.PVK);
            if (pvkEnigma == null)
            {
                serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PVK_KEYS_NOT_FOUND;
                return serviceEntityResponseForPinChange;
            }

            var pvk = pvkEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.GenerateAvisapvvRequestCommand;
            const string hsmResponseCommand = HsmCommand.GenerateAvisapvvResponseCommand;
            var accountNumber = pan.Substring(pan.Length - 13, 12);

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, pvk, ePinLmk, accountNumber, pvki).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);
            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.GenerateAvisapvv.NoError:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForPinChange.ResponseMessage = "No Error";
                        serviceEntityResponseForPinChange.EntityData.Pvv = pvki + Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 4);
                        break;
                    case HsmResponseCodes.GenerateAvisapvv.PinBlockKeyParityError:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PINBLOCK_KEY_PARITY_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN Block Key parity error";
                        break;
                    case HsmResponseCodes.GenerateAvisapvv.PVKNotDoubleLength:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PVK_NOT_DOUBLE_LENGTH;
                        serviceEntityResponseForPinChange.ResponseMessage = "PVK not double length";
                        break;
                    case HsmResponseCodes.GenerateAvisapvv.CommandDisabled:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForPinChange.ResponseMessage = "Command disabled";
                        break;
                    case HsmResponseCodes.GenerateAvisapvv.PinLengthMismatch:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_LENGTH_MISMATCH;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN length mismatch";
                        break;
                    case HsmResponseCodes.GenerateAvisapvv.PiNexistsineitherglobalorlocalExcludedPinTable:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.PIN_EXISTS_IN_EITHER_GLOBAL_OR_LOCAL_EXCLUDED_PIN_TABLE;
                        serviceEntityResponseForPinChange.ResponseMessage = "PIN exists in either global or local Excluded PIN Table";
                        break;
                    default:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForPinChange.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForPinChange.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForPinChange;
        }

        public ServiceEntityResponse<HsmResponses> GenerateCVVorCVC(string pan, string expDate, string serviceCode)
        {
            var serviceEntityResponseForCvcOrCvvGeneration = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var cvkAbEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.CVKA_B);
            if (cvkAbEnigma == null)
            {
                serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.CVKA_B_KEY_NOT_FOUND;
                return serviceEntityResponseForCvcOrCvvGeneration;
            }

            var cvkAb = cvkAbEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.GenerateCvcCvvRequestCommand;
            const string hsmResponseCommand = HsmCommand.GenerateCvcCvvResponseCommand;
            const string delimiter = ";";

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, cvkAb, pan, delimiter, expDate, serviceCode).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.Cvv_CvcGenerate.NoError:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = "No Error";
                        serviceEntityResponseForCvcOrCvvGeneration.EntityData.CvvOrCvc = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 3);
                        break;
                    case HsmResponseCodes.Cvv_CvcGenerate.CvkAorBparityError:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.CVKA_OR_B_PARITY_ERROR;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = "CVK A or B parity error";
                        break;
                    case HsmResponseCodes.Cvv_CvcGenerate.CvkNotDoubleLength:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.CVK_NOT_DOUBLE_LENGTH;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = "CVK not double length";
                        break;
                    case HsmResponseCodes.Cvv_CvcGenerate.CommandDisabled:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = "Command disabled";
                        break;
                    default:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForCvcOrCvvGeneration.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForCvcOrCvvGeneration;
        }

        public ServiceEntityResponse<HsmResponses> VerifyCVVorCVC(string cvv, string pan, string expDate, string serviceCode)
        {
            var serviceEntityResponseForCvcOrCvvVerification = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var cvkAbEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.CVKA_B);
            if (cvkAbEnigma == null)
            {
                serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.CVKA_B_KEY_NOT_FOUND;
                return serviceEntityResponseForCvcOrCvvVerification;
            }

            var cvkAb = cvkAbEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyCvcCvvRequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyCvcCvvResponseCommand;
            const string delimiter = ";";

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, cvkAb, cvv, pan, delimiter, expDate, serviceCode).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.Cvv_CvcVerify.NoError:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "CVV/CVC verification successfull";
                        break;
                    case HsmResponseCodes.Cvv_CvcVerify.CvvCvcVerificationfailure:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.CVV_CVC_VERIFICATION_FAILURE;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "CVV/CVC verification failure";
                        break;
                    case HsmResponseCodes.Cvv_CvcVerify.CvkAorBparityError:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.CVKA_OR_B_PARITY_ERROR;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "CVK A or B parity error";
                        break;
                    case HsmResponseCodes.Cvv_CvcVerify.CvkNotDoubleLength:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.CVK_NOT_DOUBLE_LENGTH;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "CVK not double length";
                        break;
                    case HsmResponseCodes.Cvv_CvcVerify.CommandDisabled:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "Command disabled";
                        break;
                    default:
                        serviceEntityResponseForCvcOrCvvVerification.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                serviceEntityResponseForCvcOrCvvVerification.ResponseCode = responseMessage.ResponseCode;
                serviceEntityResponseForCvcOrCvvVerification.ResponseMessage = responseMessage.ResponseMessage;
            }

            return serviceEntityResponseForCvcOrCvvVerification;
        }

        public ServicePrimitiveResponse VerifyDynamicCVVorCVC(int schemeId, int version, string pan, string panSeqNo, string expDate, string serviceCode, string atc, string dCvv, string ivcvc3, string trackData, string unpredictableNo, string cvc3)
        {
            var servicePrimitiveResponseForVerifyDynamicCvvOrCvc = new ServicePrimitiveResponse();

            var MkDcvvEnigma = EnigmaList.FirstOrDefault(r => r.ENIGMA_KEY_ID == Convert.ToInt32(ConfigurationManager.AppSettings["MkDcvvId"]));
            if (MkDcvvEnigma == null)
            {
                servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.PVK_KEYS_NOT_FOUND;
                return servicePrimitiveResponseForVerifyDynamicCvvOrCvc;
            }
            string mkdcvv = MkDcvvEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyDynamicCVVorCVCRequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyDynamicCVVorCVCResponseCommand;
            const string keyDerivationMethod = "A";
            //var keyDerivationMethod = "B";
            const string delimiter = ";";
            var trackDataLength = string.Empty;
            if (trackData != null) trackDataLength = (trackData.Length / 2).ToString();
            if (!string.IsNullOrEmpty(atc) && (atc.Length < 6)) atc = atc.PadLeft(6, '0');
            if (!string.IsNullOrEmpty(cvc3) && (cvc3.Length < 5)) cvc3 = cvc3.PadLeft(5, 'X');
            ServiceEntityResponse<HsmMessage> responseMessage;

            switch (schemeId)
            {
                case 0:
                    responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                        .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                        .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                        .Concat(version.ToString().GetBytesArrayinUtf8())
                        .Concat(mkdcvv.GetBytesArrayinUtf8())
                        .Concat(keyDerivationMethod.GetBytesArrayinUtf8())
                        .Concat(pan.GetBytesArrayinUtf8())
                        .Concat(delimiter.GetBytesArrayinUtf8())
                        .Concat(expDate.GetBytesArrayinUtf8())
                        .Concat(serviceCode.GetBytesArrayinUtf8())
                        .Concat(atc.GetBytesArrayinUtf8())
                        .Concat(dCvv.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    break;

                case 1:

                    switch (version)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(version.ToString().GetBytesArrayinUtf8())
                                .Concat(mkdcvv.GetBytesArrayinUtf8())
                                .Concat(keyDerivationMethod.GetBytesArrayinUtf8())
                                .Concat(pan.GetBytesArrayinUtf8())
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(ivcvc3.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        case 1:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(version.ToString().GetBytesArrayinUtf8())
                                .Concat(mkdcvv.GetBytesArrayinUtf8())
                                .Concat(keyDerivationMethod.GetBytesArrayinUtf8())
                                .Concat(pan.GetBytesArrayinUtf8())
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(panSeqNo.GetBytesArrayinUtf8())
                                .Concat(ivcvc3.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        case 2:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(version.ToString().GetBytesArrayinUtf8())
                                .Concat(mkdcvv.GetBytesArrayinUtf8())
                                .Concat(keyDerivationMethod.GetBytesArrayinUtf8())
                                .Concat(pan.GetBytesArrayinUtf8())
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(panSeqNo.GetBytesArrayinUtf8())
                                .Concat(trackDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(trackData))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(atc.GetBytesArrayinUtf8())
                                .Concat(cvc3.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.DCVV_UNSUPPORTED_VERSION;
                            servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "Unsupported Version";
                            return servicePrimitiveResponseForVerifyDynamicCvvOrCvc;
                    }
                    break;

                default:
                    servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                    servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "Unknown Scheme ID";
                    return servicePrimitiveResponseForVerifyDynamicCvvOrCvc;
            }

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.VerifyADynamicCVV_CVC.NoError:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "No error";
                        break;

                    case HsmResponseCodes.VerifyADynamicCVV_CVC.dCVVverificationFailure:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.DCVV_VERIFICATION_FAILURE;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "dCVV verification failure";
                        break;

                    case HsmResponseCodes.VerifyADynamicCVV_CVC.UnrecognisedSchemeVersion_IDorKeyDerivationMethod:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.UNRECOGNISED_SCHEME_VERSION_ID_OR_KEY_DERIVATION_METHOD;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "Unrecognised Scheme, Version ID or Key Derivation Method";
                        break;

                    case HsmResponseCodes.VerifyADynamicCVV_CVC.MkAcParityError:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.MK_AC_PARITY_ERROR;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "MK-AC Parity Error";
                        break;

                    case HsmResponseCodes.VerifyADynamicCVV_CVC.CommandDisabled:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "Command disabled";
                        break;

                    default:
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        servicePrimitiveResponseForVerifyDynamicCvvOrCvc.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }

            return servicePrimitiveResponseForVerifyDynamicCvvOrCvc;
        }

        public ServiceEntityResponse<HsmResponses> ArqcVerifyAndArpcGenerateForEmv311(int operationMode, int schemeId, string panAndPanSeqNo, string atc, string unpredictableNo, string tranData, string arqcOrTcOrAac, string arc, string discretionaryDataMac, string discretionaryData)
        {
            var serviceEntityResponseForArqcVerifyAndArpcGenerate = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var mkSmi = string.Empty;
            var mkAcEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_AC);
            if (mkAcEnigma == null)
            {
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MK_AC_KEY_NOT_FOUND;
                return serviceEntityResponseForArqcVerifyAndArpcGenerate;
            }

            var mkAc = mkAcEnigma.DOUBLEKEYLMK;

            if (schemeId == 0 && (operationMode == 3 || operationMode == 4))
            {
                var mkSmiEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_MAC_SMI);
                if (mkSmiEnigma == null)
                {
                    serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MK_AC_KEY_NOT_FOUND;
                    return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                }

                mkSmi = mkSmiEnigma.DOUBLEKEYLMK;
            }

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyArqcAndGenerateArpcEmv311RequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyArqcAndGenerateArpcEmv311ResponseCommand;
            var transactionDataLength = string.Empty;
            if (tranData != null)
            {
                if (tranData.Length % 8 != 0)
                {
                    tranData = schemeId == 1 ? tranData.PadRightForMultOf8ByteToStringWith80() : tranData.PadRightForMultOf8ByteToStringWithZero();
                }
                transactionDataLength = (tranData.Length / 2).ToString("X2");
            }
            var discretionaryDataLength = string.Empty;
            if (discretionaryData != null) discretionaryDataLength = (discretionaryData.Length / 2).ToString("X2");
            const string delimiter = ";";
            ServiceEntityResponse<HsmMessage> responseMessage;

            switch (operationMode)
            {
                case 0:
                    switch (schemeId)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        case 1:
                        case 2:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                case 1:
                    switch (schemeId)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(arc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        case 1:
                        case 2:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(arc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                case 2:
                    switch (schemeId)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(arc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;
                        case 1:
                        case 2:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(arc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                case 3:
                    switch (schemeId)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(mkSmi.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(discretionaryDataMac))
                                .Concat(discretionaryDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(discretionaryData)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                case 4:
                    switch (schemeId)
                    {
                        case 0:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkAc.GetBytesArrayinUtf8())
                                .Concat(mkSmi.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(atc))
                                .Concat(Encode.Pack(unpredictableNo))
                                .Concat(transactionDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(tranData))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(arqcOrTcOrAac))
                                .Concat(Encode.Pack(arc))
                                .Concat(Encode.Pack(discretionaryDataMac))
                                .Concat(discretionaryDataLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(discretionaryData)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                default:
                    serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_OPERATION_MODE;
                    serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Operation Mode";
                    return serviceEntityResponseForArqcVerifyAndArpcGenerate;
            }

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                byte[] data;

                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.NoError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        if (operationMode != 0)
                        {
                            data = new byte[8];
                            Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, responseMessage.EntityData.ReturnBytes.Length - data.Length, data, 0, data.Length);
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "No Error";
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.EntityData.Arpc = Encode.UnPack(data) + arc;
                        }
                        else
                        {
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "ARQC verification successfull";
                        }
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.ArqcTcAacVerificationFailed:
                        //data = new byte[8];
                        //Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, responseMessage.EntityData.ReturnBytes.Length - data.Length, data, 0, data.Length);
                        //serviceEntityResponseForArqcVerifyAndArpcGenerate.EntityData.ArqcOrTcOrAac = Encode.UnPack(data);

                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.ARQC_TC_AAC_VERIFICATION_FAILED;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "ARQC/TC/AAC verification failed";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.ModeFlagError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MODE_FLAG_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Mode Flag not 0, 1 or 2";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.UnrecognizedSchemeId:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNRECOGNIZED_SCHEME_ID;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unrecognised Scheme ID";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.MkParityError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MK_PARITY_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "MK parity error";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.CommandDisabled:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Command disabled";
                        break;

                    default:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = responseMessage.ResponseCode;
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = responseMessage.ResponseMessage;
            }

            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
        }

        public ServiceEntityResponse<HsmResponses> ArqcVerifyAndArpcGenerateForEmv4x(int operationMode, int schemeId, string panAndPanSeqNo, string atc, string unpredictableNo, string tranData, string arqcOrTcOrAac, string arc, string discretionaryDataMac, string discretionaryData)
        {
            var serviceEntityResponseForArqcVerifyAndArpcGenerate = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var mkAcEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_AC);
            if (mkAcEnigma == null)
            {
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MK_AC_KEY_NOT_FOUND;
                return serviceEntityResponseForArqcVerifyAndArpcGenerate;
            }

            var mkAc = mkAcEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.VerifyArqcAndGenerateArpcEmv4XRequestCommand;
            const string hsmResponseCommand = HsmCommand.VerifyArqcAndGenerateArpcEmv4XResponseCommand;
            var transactionDataLength = string.Empty;
            if (tranData != null)
            {
                if (tranData.Length % 8 != 0)
                {
                    tranData = tranData.PadRightForMultOf8ByteToStringWith80();
                }
                transactionDataLength = (tranData.Length / 2).ToString("X2");
            }

            const string delimiter = ";";

            ServiceEntityResponse<HsmMessage> responseMessage;

            switch (operationMode)
            {
                case 1:
                    switch (schemeId)
                    {
                        case 2:
                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                               .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                               .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                               .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                               .Concat(mkAc.GetBytesArrayinUtf8())
                               .Concat(Encode.Pack(panAndPanSeqNo))
                               .Concat(Encode.Pack(atc))
                               .Concat(transactionDataLength.GetBytesArrayinUtf8())
                               .Concat(Encode.Pack(tranData))
                               .Concat(delimiter.GetBytesArrayinUtf8())
                               .Concat(Encode.Pack(arqcOrTcOrAac))
                               .Concat(Encode.Pack(arc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
                    }
                    break;

                default:
                    serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNKNOWN_OPERATION_MODE;
                    serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown Operation Mode";
                    return serviceEntityResponseForArqcVerifyAndArpcGenerate;
            }

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                byte[] data;

                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.NoError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        if (operationMode != 0)
                        {
                            data = new byte[4];
                            Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, ActiveHsmParam.HEADER_LENGTH + data.Length, data, 0, data.Length);
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "No Error";
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.EntityData.Arpc = Encode.UnPack(data) + arc + "0000";
                        }
                        else
                        {
                            serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "ARQC verification successfull";
                        }
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.ArqcTcAacVerificationFailed:
                        //data = new byte[4];
                        //Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, 12, data, 0, data.Length);
                        //serviceEntityResponseForArqcVerifyAndArpcGenerate.EntityData.ArqcOrTcOrAac = Encode.UnPack(data);

                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.ARQC_TC_AAC_VERIFICATION_FAILED;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "ARQC/TC/AAC verification failed";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.ModeFlagError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MODE_FLAG_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Mode Flag not 0, 1 or 2";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.UnrecognizedSchemeId:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.UNRECOGNIZED_SCHEME_ID;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unrecognised Scheme ID";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.MkParityError:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.MK_PARITY_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "MK parity error";
                        break;

                    case HsmResponseCodes.VisaArqcVerifyAndArpcGenerate.CommandDisabled:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Command disabled";
                        break;

                    default:
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseCode = responseMessage.ResponseCode;
                serviceEntityResponseForArqcVerifyAndArpcGenerate.ResponseMessage = responseMessage.ResponseMessage;
            }

            return serviceEntityResponseForArqcVerifyAndArpcGenerate;
        }

        public ServiceEntityResponse<HsmResponses> GenerateSecureMessageForEmv311(int operationMode, int schemeId, string panAndPanSeqNo, string integritySessionDataOrAtc, string plainTextMessage, string transportKey, string confidentialitySessionDataOrAtc, string cipherTextMessageData, int? destinationPinBlockFormatCode, string pan)
        {
            var serviceEntityResponseForGenerateSecureMessage = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };
            var mkAc = string.Empty;
            var mkSmc = string.Empty;
            int? sourcePinEncryptionKeyType = null;
            var sourcePinEncryptionKey = string.Empty;
            var sourcePinBlockFormatCode = string.Empty;

            var mkSmiEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_MAC_SMI);
            if (mkSmiEnigma == null)
            {
                serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MK_SMI_KEY_NOT_FOUND;
                return serviceEntityResponseForGenerateSecureMessage;
            }

            var mkSmi = mkSmiEnigma.DOUBLEKEYLMK;

            if (operationMode == 3 || operationMode == 4)
            {
                var mkAcEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_AC);
                if (mkAcEnigma == null)
                {
                    serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MK_AC_KEY_NOT_FOUND;
                    return serviceEntityResponseForGenerateSecureMessage;
                }

                mkAc = mkAcEnigma.DOUBLEKEYLMK;

                var sourcePinEncryptionKeyEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.PEK_IWK);
                if (sourcePinEncryptionKeyEnigma == null)
                {
                    serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                    return serviceEntityResponseForGenerateSecureMessage;
                }
                sourcePinEncryptionKey = sourcePinEncryptionKeyEnigma.DOUBLEKEYLMK;
                sourcePinEncryptionKeyType = Convert.ToInt32(ConfigurationManager.AppSettings["PinEncryptionKeyType"]);
                sourcePinBlockFormatCode = ConfigurationManager.AppSettings["SourcePinBlockFormatCode"];
            }

            if (operationMode == 2 || operationMode == 4)
            {
                var mkSmcEnigma = EnigmaList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaKeyTypes.MK_ENC_SMC);
                if (mkSmcEnigma == null)
                {
                    serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MK_SMC_KEY_NOT_FOUND;
                    return serviceEntityResponseForGenerateSecureMessage;
                }

                mkSmc = mkSmcEnigma.DOUBLEKEYLMK;
            }

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.GenerateSecureMessageEmv311RequestCommand;
            const string hsmResponseCommand = HsmCommand.GenerateSecureMessageEmv311ResponseCommand;
            var plainTextMessageLength = (plainTextMessage.Length / 2).ToString("X4");
            var offset = plainTextMessageLength;
            var cipherTextMessageDataLength = (!string.IsNullOrEmpty(cipherTextMessageData)) ? (cipherTextMessageData.Length / 2).ToString("X4") : null;
            const string delimiter = ";";
            var accountNumber = (!string.IsNullOrEmpty(pan)) ? pan.Substring(pan.Length - 13, 12) : null;
            ServiceEntityResponse<HsmMessage> responseMessage;

            int[] availabledestinationPinBlockFormatCode = { 34, 35, 41, 42 };
            if (destinationPinBlockFormatCode.HasValue && (!availabledestinationPinBlockFormatCode.Contains(destinationPinBlockFormatCode.Value)))
            {
                serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNSUPPORTED_DESTINATION_PIN_BLOCK_FORMAT_CODE;
                serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unsupported Destination Pin Block Format Code";
                return serviceEntityResponseForGenerateSecureMessage;
            }

            int[] availableSchemeId = { 0, 1, 2 };
            if (!availableSchemeId.Contains(schemeId))
            {
                serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme ID";
                return serviceEntityResponseForGenerateSecureMessage;
            }

            if (schemeId == 0 || schemeId == 2)
            {
                if (!string.IsNullOrEmpty(integritySessionDataOrAtc) && (integritySessionDataOrAtc.Length < 16))
                    integritySessionDataOrAtc = integritySessionDataOrAtc.PadLeft(16, '0');
                if (!string.IsNullOrEmpty(confidentialitySessionDataOrAtc) && (confidentialitySessionDataOrAtc.Length < 16))
                    confidentialitySessionDataOrAtc = confidentialitySessionDataOrAtc.PadLeft(16, '0');
            }

            switch (operationMode)
            {
                case 0: //Mode Flag=0 Provide only Integrity functionality
                    switch (schemeId)
                    {
                        case 0: //Mode Flag=0 Scheme ID=0 Visa VIS
                        case 1: //Mode Flag=0 Scheme ID=1

                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkSmi.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(integritySessionDataOrAtc))
                                .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(plainTextMessage))
                                .Concat(delimiter.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        case 2: //Mode Flag=0 Scheme ID=2

                            responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                                .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                                .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                                .Concat(mkSmi.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(panAndPanSeqNo))
                                .Concat(Encode.Pack(integritySessionDataOrAtc))
                                .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(plainTextMessage))
                                .Concat(delimiter.GetBytesArrayinUtf8())
                                .Concat(Encode.Pack(confidentialitySessionDataOrAtc)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                            break;

                        default:
                            serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                            serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme ID";
                            return serviceEntityResponseForGenerateSecureMessage;
                    }
                    break;

                case 1: //Mode Flag=1

                    responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                        .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                        .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                        .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                        .Concat(mkSmi.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(panAndPanSeqNo))
                        .Concat(Encode.Pack(integritySessionDataOrAtc))
                        .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(plainTextMessage))
                        .Concat(delimiter.GetBytesArrayinUtf8())
                        .Concat(transportKey.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                        .Concat(offset.GetBytesArrayinUtf8())
                        .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(cipherTextMessageData))
                        .Concat(delimiter.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    break;

                case 2: //Mode Flag=2

                    responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                        .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                        .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                        .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                        .Concat(mkSmi.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(panAndPanSeqNo))
                        .Concat(Encode.Pack(integritySessionDataOrAtc))
                        .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(plainTextMessage))
                        .Concat(delimiter.GetBytesArrayinUtf8())
                        .Concat(mkSmc.GetBytesArrayinUtf8())
                        .Concat(transportKey.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                        .Concat(offset.GetBytesArrayinUtf8())
                        .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                        .Concat(Encode.Pack(cipherTextMessageData))
                        .Concat(delimiter.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    break;

                case 3: //Mode Flag=3

                    if (destinationPinBlockFormatCode == 41 || destinationPinBlockFormatCode == 42)
                    {
                        responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                            .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                            .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                            .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                            .Concat(mkSmi.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(panAndPanSeqNo))
                            .Concat(Encode.Pack(integritySessionDataOrAtc))
                            .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(plainTextMessage))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                            .Concat(offset.GetBytesArrayinUtf8())
                            .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(cipherTextMessageData))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKeyType.Value.ToString().GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKey.GetBytesArrayinUtf8())
                            .Concat(sourcePinBlockFormatCode.GetBytesArrayinUtf8())
                            .Concat(destinationPinBlockFormatCode.ToString().GetBytesArrayinUtf8())
                            .Concat(mkAc.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    }
                    else
                    {
                        responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                            .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                            .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                            .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                            .Concat(mkSmi.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(panAndPanSeqNo))
                            .Concat(Encode.Pack(integritySessionDataOrAtc))
                            .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(plainTextMessage))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                            .Concat(offset.GetBytesArrayinUtf8())
                            .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(cipherTextMessageData))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKeyType.Value.ToString().GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKey.GetBytesArrayinUtf8())
                            .Concat(sourcePinBlockFormatCode.GetBytesArrayinUtf8())
                            .Concat(destinationPinBlockFormatCode.ToString().GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    }
                    break;

                case 4: //Mode Flag=4 (PIN CHANGE)

                    if (destinationPinBlockFormatCode == 41 || destinationPinBlockFormatCode == 42)
                    {
                        responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                            .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                            .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                            .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                            .Concat(mkSmi.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(panAndPanSeqNo))
                            .Concat(Encode.Pack(integritySessionDataOrAtc))
                            .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(plainTextMessage))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(mkSmc.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                            .Concat(offset.GetBytesArrayinUtf8())
                            .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(cipherTextMessageData))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKeyType.Value.ToString().GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKey.GetBytesArrayinUtf8())
                            .Concat(sourcePinBlockFormatCode.GetBytesArrayinUtf8())
                            .Concat(destinationPinBlockFormatCode.ToString().GetBytesArrayinUtf8())
                            .Concat(accountNumber.GetBytesArrayinUtf8())
                            .Concat(mkAc.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    }
                    else
                    {
                        responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                            .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                            .Concat(operationMode.ToString().GetBytesArrayinUtf8())
                            .Concat(schemeId.ToString().GetBytesArrayinUtf8())
                            .Concat(mkSmi.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(panAndPanSeqNo))
                            .Concat(Encode.Pack(integritySessionDataOrAtc))
                            .Concat(plainTextMessageLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(plainTextMessage))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(mkSmc.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(confidentialitySessionDataOrAtc))
                            .Concat(offset.GetBytesArrayinUtf8())
                            .Concat(cipherTextMessageDataLength.GetBytesArrayinUtf8())
                            .Concat(Encode.Pack(cipherTextMessageData))
                            .Concat(delimiter.GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKeyType.Value.ToString().GetBytesArrayinUtf8())
                            .Concat(sourcePinEncryptionKey.GetBytesArrayinUtf8())
                            .Concat(sourcePinBlockFormatCode.GetBytesArrayinUtf8())
                            .Concat(destinationPinBlockFormatCode.ToString().GetBytesArrayinUtf8())
                            .Concat(accountNumber.GetBytesArrayinUtf8()).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);
                    }
                    break;

                default:
                    serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_OPERATION_MODE;
                    serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Operation Mode";
                    return serviceEntityResponseForGenerateSecureMessage;
            }

            var offsetForParse = 0;
            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                offsetForParse += ActiveHsmParam.HEADER_LENGTH + 2;

                var errorCode = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(offsetForParse, 2);
                offsetForParse += 2;

                switch (errorCode)
                {
                    case HsmResponseCodes.GenerateSecureMessage.NoError:

                        var mac = new byte[8];
                        Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, offsetForParse, mac, 0, mac.Length);
                        offsetForParse += mac.Length;

                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "No Error";
                        serviceEntityResponseForGenerateSecureMessage.EntityData.Mac = Encode.UnPack(mac);

                        if (operationMode != 0)
                        {
                            var reEncryptedCipherTextDataLength = new byte[4];
                            Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, offsetForParse, reEncryptedCipherTextDataLength, 0, 4);
                            offsetForParse += 4;

                            var cipherint = int.Parse(Encoding.UTF8.GetString(reEncryptedCipherTextDataLength), NumberStyles.AllowHexSpecifier);
                            var reEncryptedCipherTextData = new byte[cipherint];
                            Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, offsetForParse, reEncryptedCipherTextData, 0, cipherint);

                            serviceEntityResponseForGenerateSecureMessage.EntityData.CipherText = Encode.UnPack(reEncryptedCipherTextData);
                            switch (schemeId)
                            {
                                case 0: //Visa
                                    serviceEntityResponseForGenerateSecureMessage.EntityData.PinScript = PreprePinScript(ConfigurationManager.AppSettings["PinChangeAPDUInstructionForVISA"] + serviceEntityResponseForGenerateSecureMessage.EntityData.CipherText + serviceEntityResponseForGenerateSecureMessage.EntityData.Mac.Substring(0, 8))/*4 byte'ı alınacak*/;
                                    break;
                                case 1: //MasterCard
                                    serviceEntityResponseForGenerateSecureMessage.EntityData.PinScript = PreprePinScript(ConfigurationManager.AppSettings["PinChangeAPDUInstructionForMC"] + serviceEntityResponseForGenerateSecureMessage.EntityData.CipherText + serviceEntityResponseForGenerateSecureMessage.EntityData.Mac.Substring(0, 16))/*8 byte*/;
                                    break;
                                case 2: //Amex
                                    serviceEntityResponseForGenerateSecureMessage.EntityData.PinScript = PreprePinScript(ConfigurationManager.AppSettings["PinChangeAPDUInstructionForAMEX"] + serviceEntityResponseForGenerateSecureMessage.EntityData.CipherText + serviceEntityResponseForGenerateSecureMessage.EntityData.Mac.Substring(0, 16))/*8 byte*/;
                                    break;
                            }
                        }
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.ModeFlagError:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MODE_FLAG_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Mode-Flag not set to 0,1,2,3 or 4";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.UnrecognizedSchemeId:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNRECOGNIZED_SCHEME_ID;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unrecognized Scheme ID";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.InvalidOffset:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.INVALID_OFFSET;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Invalid Offset";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.InvalidCiphertextMessageLengthParameter:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.INVALID_CIPHER_TEXT_MESSAGE_LENGTH_PARAMETER;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Invalid ciphertext message length parameter";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.CiphertextMessageLengthError:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.CIPHER_TEXT_MESSAGE_LENGTH_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Ciphertext message length error";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.TKorZPK_TPKParityError:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.TK_ZPK_OR_TPK_PARITY_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "TK or ZPK/TPK parity error";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.MK_SMIParityError:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MK_SMI_PARITY_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "MK-SMI parity error";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.MK_SMCParityError:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.MK_SMC_PARITY_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "MK-SMC parity error";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.SourcePINEncryptionKeyTypeNotSetinValidRange:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.SOURCE_PIN_ENCRYPTION_KEY_TYPE_NOT_SET_IN_VALID_RANGE;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Source PIN Encryption Key Type, not set to 0 or 1";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.InvalidMessageHeader:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.INVALID_MESSAGE_HEADER;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Invalid message header";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.CommandDisabled:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Command disabled";
                        break;

                    case HsmResponseCodes.GenerateSecureMessage.PinBlockFormatHasBeenDisaled:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.PINBLOCK_FORMAT_HAS_BEEN_DISALED;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "PIN Block format has been disabled";
                        break;

                    default:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = responseMessage.ResponseMessage;
                        break;

                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForGenerateSecureMessage;
        }

        public ServiceEntityResponse<HsmResponses> ImportKey(string encKeyZMK, bool UseAtallaVariant)
        {
            var serviceEntityResponseForImportKey = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            var KekEnigma = EnigmaDefaultKeyList.FirstOrDefault(r => r.KEY_TYPE == (int)EnigmaDefaultKeyTypes.KEK);
            if (KekEnigma == null)
            {
                serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.PIN_ENCRYPTION_KEY_NOT_FOUND;
                return serviceEntityResponseForImportKey;
            }

            var Kek = KekEnigma.DOUBLEKEYLMK;

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.ImportKeyA6RequestCommand;
            const string hsmResponseCommand = HsmCommand.ImportKeyA6ResponseCommand;
            var KeyType = "001";
            encKeyZMK = "X" + encKeyZMK;
            var KeySchemaAndAtallaVar = "U";
            if (UseAtallaVariant)
                KeySchemaAndAtallaVar = "U1";

            var requestMessage = string.Concat(headerMessage, hsmRequestCommand, KeyType, Kek, encKeyZMK, KeySchemaAndAtallaVar).GetBytesArrayinUtf8();

            var responseMessage = HsmMessagingHelper.HsmMessaging(requestMessage, ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.ImportKey.NoError:
                        serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForImportKey.EntityData.KeyUnderLmk = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 4, 33);
                        serviceEntityResponseForImportKey.EntityData.KCV = Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 37, 6);
                        serviceEntityResponseForImportKey.ResponseMessage = "Key import successfull";
                        break;
                    case HsmResponseCodes.ImportKey.KeyParityError:
                        serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.KEY_PARITY_ERROR;
                        serviceEntityResponseForImportKey.ResponseMessage = "Key parity error";
                        break;
                    case HsmResponseCodes.ImportKey.ZMKParityError:
                        serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.ZMK_PARITY_ERROR;
                        serviceEntityResponseForImportKey.ResponseMessage = "ZMK parity error";
                        break;
                    case HsmResponseCodes.VerifyAnInterchangePin.CommandDisabled:
                        serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForImportKey.ResponseMessage = "Command disabled";
                        break;
                    default:
                        serviceEntityResponseForImportKey.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForImportKey.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {

                serviceEntityResponseForImportKey.ResponseCode = responseMessage.ResponseCode;
                serviceEntityResponseForImportKey.ResponseMessage = responseMessage.ResponseMessage;
            }

            return serviceEntityResponseForImportKey;
        }

        public ServiceEntityResponse<HsmResponses> EncrypteDataWithBinaryInputBinaryOutput(string dataForEncrypte)
        {
            var serviceEntityResponseForEncrypteDataModel = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            //var encrypteDecrypteKey = EnigmaList.First(r => r.ENIGMA_KEY_ID == Convert.ToInt32(ConfigurationManager.AppSettings["DataEncDecKeyId"])).DOUBLEKEYLMK;
            //if (encrypteDecrypteKey == null)
            //{
            //    serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.DATA_ENC_DEC__KEY_NOT_FOUND;
            //    return serviceEntityResponseForEncrypteDataModel;
            //}

            // TODO : Db'den gelecek
            var encrypteDecrypteKey = "U63810D5B894E1DFC9E2B6CD57163D9B0";

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.EncryptDataBlockRequestCommand;
            const string hsmResponseCommand = HsmCommand.EncryptDataBlockResponseCommand;
            const string modeFlag = "00"; //decryption mode (ECB)
            const string inputFormatFlag = "0"; //Bin
            const string outputFormatFlag = "0"; //Bin
            const string keyType = "00B"; //DEK (encrypted under LMK pair 32-33)
            var paddedmessage = CommonHelper.PadForMultOf8ByteToByte(dataForEncrypte.Trim().GetBytesArrayinUtf8());
            var messageLength = (paddedmessage.Length).ToString("X4");

            var responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                    .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                    .Concat(modeFlag.GetBytesArrayinUtf8())
                    .Concat(inputFormatFlag.GetBytesArrayinUtf8())
                    .Concat(outputFormatFlag.GetBytesArrayinUtf8())
                    .Concat(keyType.GetBytesArrayinUtf8())
                    .Concat(encrypteDecrypteKey.GetBytesArrayinUtf8())
                    .Concat(messageLength.GetBytesArrayinUtf8())
                    .Concat(paddedmessage).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.EncrypteDecrypteData.NoError:
                        var data = new byte[paddedmessage.Length];
                        Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, responseMessage.EntityData.ReturnBytes.Length - data.Length, data, 0, data.Length);

                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "No Error";
                        serviceEntityResponseForEncrypteDataModel.EntityData.EncryptedData = Encode.UnPack(data);
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidModeFlagField:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.INVALID_MODE_FLAG_FIELD;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Invalid Mode Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidInputFormatFlagField:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.INVALID_INPUT_FORMAT_FLAG_FIELD;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Invalid Input Format Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidOutputFormatFlagField:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.INVALID_OUTPUT_FORMAT_FLAG_FIELD;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Invalid Output Format Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidKeyTypeField:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.INVALID_KEY_TYPE_FIELD;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Invalid Key Type field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidMessageLengthField:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.INVALID_MESSAGE_LENGTH_FIELD;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Invalid Message Length field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.EncryptionKeyParityError:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.ENCRYPTION_KEY_PARITY_ERROR;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Encryption Key Parity Error";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.IllegalMessageFormat:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.ILLEGAL_MESSAGE_FORMAT;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Illegal Message Format";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.CommandNotLicensed:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.COMMAND_NOT_LICENSED;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Command not licensed";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.CommandDisabled:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Command disabled";
                        break;

                    default:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = responseMessage.ResponseMessage;
                        break;

                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForEncrypteDataModel.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForEncrypteDataModel.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForEncrypteDataModel;
        }

        public ServiceEntityResponse<HsmResponses> DecrypteDataWithBinaryInputBinaryOutput(string dataForDecrypte)
        {
            var serviceEntityResponseForHsmMessagingResponseModel = new ServiceEntityResponse<HsmResponses>
            {
                EntityData = new HsmResponses()
            };

            //var encrypteDecrypteKey = EnigmaList.First(r => r.ENIGMA_KEY_ID == Convert.ToInt32(ConfigurationManager.AppSettings["DataEncDecKeyId"])).DOUBLEKEYLMK;
            //if (encrypteDecrypteKey == null)
            //{
            //    serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.DATA_ENC_DEC__KEY_NOT_FOUND;
            //    return serviceEntityResponseForHsmMessagingResponseModel;
            //}

            // TODO : Db'den gelecek
            var encrypteDecrypteKey = "U63810D5B894E1DFC9E2B6CD57163D9B0";

            var headerMessage = CommonHelper.GenerateRandomNumber(ActiveHsmParam.HEADER_LENGTH);
            const string hsmRequestCommand = HsmCommand.DecryptDataBlockRequestCommand;
            const string hsmResponseCommand = HsmCommand.DecryptDataBlockResponseCommand;
            const string modeFlag = "00"; //decryption mode (ECB)
            const string inputFormatFlag = "0"; //Bin
            const string outputFormatFlag = "0"; //Bin
            const string keyType = "00B"; //DEK (encrypted under LMK pair 32-33).
            var messageLength = (dataForDecrypte.Length / 2).ToString("X4");

            var responseMessage = HsmMessagingHelper.HsmMessaging(headerMessage.GetBytesArrayinUtf8()
                .Concat(hsmRequestCommand.GetBytesArrayinUtf8())
                .Concat(modeFlag.GetBytesArrayinUtf8())
                .Concat(inputFormatFlag.GetBytesArrayinUtf8())
                .Concat(outputFormatFlag.GetBytesArrayinUtf8())
                .Concat(keyType.GetBytesArrayinUtf8())
                .Concat(encrypteDecrypteKey.GetBytesArrayinUtf8())
                .Concat(messageLength.GetBytesArrayinUtf8())
                .Concat(Encode.Pack(dataForDecrypte)).ToArray(), ActiveHsmParam.IP, ActiveHsmParam.PORT);

            if ((responseMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(0, ActiveHsmParam.HEADER_LENGTH) == headerMessage)
                && (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH, 2) == hsmResponseCommand))
            {
                switch (Encoding.UTF8.GetString(responseMessage.EntityData.ReturnBytes).Substring(ActiveHsmParam.HEADER_LENGTH + 2, 2))
                {
                    case HsmResponseCodes.EncrypteDecrypteData.NoError:
                        var data = new byte[dataForDecrypte.Length / 2];
                        Buffer.BlockCopy(responseMessage.EntityData.ReturnBytes, responseMessage.EntityData.ReturnBytes.Length - data.Length, data, 0, data.Length);
                        
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "No Error";

                        List<byte> temp = new List<byte>();
                        temp.InsertRange(0, data);
                        temp.RemoveRange(data.Length - data[data.Length - 1], data[data.Length - 1]);
                        serviceEntityResponseForHsmMessagingResponseModel.EntityData.DecryptedData = Encoding.ASCII.GetString(temp.ToArray());
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidModeFlagField:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.INVALID_MODE_FLAG_FIELD;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Invalid Mode Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidInputFormatFlagField:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.INVALID_INPUT_FORMAT_FLAG_FIELD;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Invalid Input Format Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidOutputFormatFlagField:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.INVALID_OUTPUT_FORMAT_FLAG_FIELD;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Invalid Output Format Flag field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidKeyTypeField:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.INVALID_KEY_TYPE_FIELD;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Invalid Key Type field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.InvalidMessageLengthField:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.INVALID_MESSAGE_LENGTH_FIELD;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Invalid Message Length field";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.EncryptionKeyParityError:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.ENCRYPTION_KEY_PARITY_ERROR;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Encryption Key Parity Error";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.IllegalMessageFormat:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.ILLEGAL_MESSAGE_FORMAT;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Illegal Message Format";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.CommandNotLicensed:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.COMMAND_NOT_LICENSED;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Command not licensed";
                        break;

                    case HsmResponseCodes.EncrypteDecrypteData.CommandDisabled:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.COMMAND_DISABLED;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Command disabled";
                        break;

                    default:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.HSM_GENERIC_ERROR;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = "Unknown HSM response code";
                        break;
                }
            }
            else
            {
                switch (responseMessage.ResponseCode)
                {
                    case ResponseCodesInternal.HSM_CONNECTION_ERROR:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = responseMessage.ResponseMessage;
                        break;

                    case ResponseCodesInternal.SYSTEM_ERROR:
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                        serviceEntityResponseForHsmMessagingResponseModel.ResponseMessage = responseMessage.ResponseMessage;
                        break;
                }
            }

            return serviceEntityResponseForHsmMessagingResponseModel;
        }

        private string PreprePinScript(string data)
        {
            const string scriptIdentifierTag = IccTag.IssuerScriptIdentifier;
            const string scriptIdLength = "04";
            var scriptId = ConfigurationManager.AppSettings["ScriptIdForPinScript"];
            const string scriptCommandTag = "86";
            var pinScriptLength = ((data.Length) / 2).ToString("X2");

            //var totlLength = ((scriptIdentifierTag + scriptIdLength + scriptId + scriptCommandTag + pinScriptLength + data).Length / 2).ToString("X2");
            //return string.Format("{0}{1}{2}{3}{4}{5}{6}", totlLength, scriptIdentifierTag, scriptIdLength, scriptId, scriptCommandTag, pinScriptLength, data);

            return string.Format("{0}{1}{2}{3}{4}{5}", scriptIdentifierTag, scriptIdLength, scriptId, scriptCommandTag, pinScriptLength, data);
        }
    }
}