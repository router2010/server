using System;
using System.Configuration;
using System.Globalization;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Hsm.HsmProcessors;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Hsm.HsmOperations
{
    public class HsmOperations
    {
        public ServiceEntityResponse<HsmResponses> PinInquiry(CardDataDto cardData, string pinBlock)
        {
            CARD_STATUS_LOG cardStatusLog = null;
            var PinInquiryResponse = CheckRequiredField("PinInquiry", null, cardData, pinBlock, null, null);
            if (PinInquiryResponse.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return PinInquiryResponse;

            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            var updatestatus = false;
            PinInquiryResponse = hsmProcessor.PinVerify(pinBlock, cardData.Card.CARDNO, cardData.Card.PVV);

            switch (PinInquiryResponse.ResponseCode)
            {
                case ResponseCodesInternal.SUCCESSFUL:
                    if ((cardData.Card.PINTRYCOUNT > 0) && (cardData.Card.PINTRYCOUNT < cardData.Cardproduct.ALLOWABLE_PIN_TRY_COUNT))
                    {
                        cardData.Card.PINTRYCOUNT = 0;
                        cardData.CardpinStat.CARD_ID = cardData.Card.CARD_ID;
                        cardData.CardpinStat.PIN_TRY_COUNT = cardData.Card.PINTRYCOUNT.GetValueOrDefault();
                        cardData.CardpinStat.WRONG_PIN_DATE = DateTime.Now;

                        updatestatus = true;
                    }
                    PinInquiryResponse.ResponseCode = PinInquiryResponse.ResponseCode;
                    PinInquiryResponse.ResponseMessage = "Pin Verification Successfull";
                    break;
                case ResponseCodesInternal.PIN_VERIFICATION_FAILURE:
                    cardData.Card.PINTRYCOUNT += 1;
                    cardData.Card.LAST_WRONG_PIN_TRY_DATE = DateTime.Now;

                    cardData.CardpinStat.CARD_ID = cardData.Card.CARD_ID;
                    cardData.CardpinStat.PIN_TRY_COUNT = cardData.Card.PINTRYCOUNT.GetValueOrDefault();
                    cardData.CardpinStat.WRONG_PIN_DATE = DateTime.Now;

                    if (cardData.Card.PINTRYCOUNT == cardData.Cardproduct.ALLOWABLE_PIN_TRY_COUNT)
                    {
                        cardStatusLog = new CARD_STATUS_LOG
                        {
                            CARD_ID = cardData.Card.CARD_ID,
                            SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                            INSERTDATE = DateTime.Now,
                            OLD_STATUS = cardData.Card.STATUS,
                            NEW_STATUS = (int)CardStatus.BLOCKED
                        };

                        cardData.Card.STATUS = (int)CardStatus.BLOCKED;
                        PinInquiryResponse.ResponseCode = ResponseCodesInternal.ALLOWABLE_PIN_TRIES_EXCEEDED;
                        PinInquiryResponse.ResponseMessage = "Pin Try Limet Exceeded";
                    }
                    else
                    {
                        PinInquiryResponse.ResponseCode = PinInquiryResponse.ResponseCode;
                        PinInquiryResponse.ResponseMessage = PinInquiryResponse.ResponseMessage;
                    }
                    updatestatus = true;
                    break;
            }

            PinInquiryResponse.ResponseCode = PinInquiryResponse.ResponseCode;
            PinInquiryResponse.ResponseMessage = PinInquiryResponse.ResponseMessage;

            if (!updatestatus) return PinInquiryResponse;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                var servicePrimitiveResponseForUpdateCard = unitOfWork.TransactionRepository.UpdateCard(cardData.Card, cardStatusLog);
                unitOfWork.TransactionRepository.InsertCardPinStat(cardData.CardpinStat);

                if (servicePrimitiveResponseForUpdateCard.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    return PinInquiryResponse;
            }
            PinInquiryResponse.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
            PinInquiryResponse.ResponseMessage = "System Error";

            return PinInquiryResponse;
        }

        public ServiceEntityResponse<HsmResponses> GenerateSecureMessage(IccContainer iccContainer, CardDataDto cardData) //EMV Pin Change(Generate Pin Script)
        {
            var serviceEntityResponseForGenerateSecureMessage = CheckRequiredField("GenerateSecureMessage", iccContainer, cardData, null, null, null);
            if (serviceEntityResponseForGenerateSecureMessage.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return serviceEntityResponseForGenerateSecureMessage;
            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            int? schemeId;
            int? destinationPinBlockFormatCode;
            const int operationModeForGenerateSecureMessage = 4; //Generate pin script (Pin Change)
            switch (iccContainer.DedicatedFileName.Substring(0, 10))
            {
                case "A000000003": //Visa International
                case "A000000098": //Visa USA
                    var plainTextMessageForVisa = ConfigurationManager.AppSettings["PinChangeAPDUInstructionForVISA"] + iccContainer.ApplicationTransactionCounter + iccContainer.ApplicationCryptogram;
                    var cvnVisa = int.Parse(iccContainer.IssuerApplicationData.Substring(4, 2), NumberStyles.HexNumber);
                    if (cvnVisa == 10 || cvnVisa == 18)
                    {
                        schemeId = 0;
                        destinationPinBlockFormatCode = Convert.ToInt32(ConfigurationManager.AppSettings["DestinaionPinBlockFormatCodeVisa"]);
                        serviceEntityResponseForGenerateSecureMessage = hsmProcessor.GenerateSecureMessageForEmv311(operationModeForGenerateSecureMessage, schemeId.Value, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter, plainTextMessageForVisa, null, iccContainer.ApplicationTransactionCounter, iccContainer.SecondaryPinBlock, destinationPinBlockFormatCode, cardData.Card.CARDNO);

                    }
                    else //Unknown SchemeId
                    {
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme Id";
                    }
                    break;
                case "A000000004": //Mastercard International
                    var plainTextMessageForMc = ConfigurationManager.AppSettings["PinChangeAPDUInstructionForMC"] + iccContainer.ApplicationTransactionCounter + iccContainer.ApplicationCryptogram;
                    var cvnMC = iccContainer.IssuerApplicationData.Substring(2, 2);
                    if (cvnMC == "10" || cvnMC == "11")
                    {
                        schemeId = 1;
                        destinationPinBlockFormatCode = Convert.ToInt32(ConfigurationManager.AppSettings["DestinaionPinBlockFormatCodeMc"]);
                        serviceEntityResponseForGenerateSecureMessage = hsmProcessor.GenerateSecureMessageForEmv311(operationModeForGenerateSecureMessage, schemeId.Value, cardData.PANANDPANSEQNO, iccContainer.ApplicationCryptogram, plainTextMessageForMc, null, iccContainer.ApplicationCryptogram/*emrah*/, iccContainer.SecondaryPinBlock, destinationPinBlockFormatCode, cardData.Card.CARDNO);
                    }
                    else //Unknown SchemeId
                    {
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme Id";
                    }
                    break;
                case "A000000025": //American Express
                    var plainTextMessageForAmex = ConfigurationManager.AppSettings["PinChangeAPDUInstructionForAMEX"] + iccContainer.ApplicationTransactionCounter + iccContainer.ApplicationCryptogram;
                    var cvnAmex = iccContainer.IssuerApplicationData.Substring(4, 2);
                    if (cvnAmex == "01")
                    {
                        schemeId = 2;
                        destinationPinBlockFormatCode = Convert.ToInt32(ConfigurationManager.AppSettings["DestinaionPinBlockFormatCodeAmex"]);
                        serviceEntityResponseForGenerateSecureMessage = hsmProcessor.GenerateSecureMessageForEmv311(operationModeForGenerateSecureMessage, schemeId.Value, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter, plainTextMessageForAmex, null, iccContainer.ApplicationTransactionCounter, iccContainer.SecondaryPinBlock, destinationPinBlockFormatCode, cardData.Card.CARDNO);
                    }
                    else //Unknown SchemeId
                    {
                        serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme Id";
                    }
                    break;
                default:
                    serviceEntityResponseForGenerateSecureMessage.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                    serviceEntityResponseForGenerateSecureMessage.ResponseMessage = "Unknown Scheme Id";
                    break;
            }

            return serviceEntityResponseForGenerateSecureMessage;
        }

        public ServiceEntityResponse<HsmResponses> VerifyArqcAndGenerateArpc(IccContainer iccContainer, CardDataDto cardData)
        {
            var arqcVerifyAndArpcGenerateForEmv311Response = CheckRequiredField("VerifyArqcAndGenerateArpc", iccContainer, cardData, null, null, null);
            if (arqcVerifyAndArpcGenerateForEmv311Response.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
            {
                arqcVerifyAndArpcGenerateForEmv311Response.MissingField = 106;
                return arqcVerifyAndArpcGenerateForEmv311Response;
            }

            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            int schemeId;
            string transactionData;
            const int operationMode = 1; //Perform ARQC Verification and ARPC Generation.
            string arc = "3030";
            switch (iccContainer.DedicatedFileName.Substring(0, 10)) //Define Card Type (Application Identifiers (AID))
            {
                case "A000000003": //Visa International
                case "A000000098": //Visa USA
                    transactionData = string.Concat(iccContainer.TransactionAmountOrAmountAuthorized, iccContainer.AmountOther,
                    iccContainer.TerminalCountryCode, iccContainer.TvrOrg, iccContainer.TransactionCurrencyCode, iccContainer.TransactionDate,
                    iccContainer.TransactionType, iccContainer.UnpredictableNumber, iccContainer.AppInterchangeProfileOrg,
                    iccContainer.ApplicationTransactionCounter, iccContainer.IssuerApplicationData.Substring(6, 7))/*cvr*/;
                    var cvnVisa = int.Parse(iccContainer.IssuerApplicationData.Substring(4, 2), NumberStyles.HexNumber);
                    if (cvnVisa == 10 || cvnVisa == 18)
                    {
                        schemeId = 0;
                        arqcVerifyAndArpcGenerateForEmv311Response = hsmProcessor.ArqcVerifyAndArpcGenerateForEmv311(operationMode, schemeId, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter /*atc*/, iccContainer.UnpredictableNumber, transactionData, iccContainer.ApplicationCryptogram/*arqc*/, arc, null, null);
                    }
                    else
                    {
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseMessage = "Unknown Scheme Id";
                    }
                    break;
                case "A000000679": //Wari
                    transactionData = string.Concat(iccContainer.TransactionAmountOrAmountAuthorized, iccContainer.AmountOther,
                    iccContainer.TerminalCountryCode, iccContainer.TvrOrg, iccContainer.TransactionCurrencyCode, iccContainer.TransactionDate,
                    iccContainer.TransactionType, iccContainer.UnpredictableNumber, iccContainer.AppInterchangeProfileOrg,
                    iccContainer.ApplicationTransactionCounter, iccContainer.IssuerApplicationData.Substring(4, 10))/*cvr*/;

                    schemeId = 2;
                    arc = "0012";
                    arqcVerifyAndArpcGenerateForEmv311Response = hsmProcessor.ArqcVerifyAndArpcGenerateForEmv4x(operationMode, schemeId, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter /*atc*/, null /*UnpredictableNumber*/, transactionData, iccContainer.ApplicationCryptogram/*arqc*/, arc, null, null);
                    break;
                case "A000000004": //Mastercard International
                    transactionData = string.Concat(iccContainer.TransactionAmountOrAmountAuthorized,
                        iccContainer.AmountOther, iccContainer.TerminalCountryCode, iccContainer.TvrOrg,
                        iccContainer.TransactionCurrencyCode, iccContainer.TransactionDate, iccContainer.TransactionType,
                        iccContainer.UnpredictableNumber, iccContainer.AppInterchangeProfileOrg,
                        iccContainer.ApplicationTransactionCounter, iccContainer.IssuerApplicationData.Substring(4, 12));/*cvr*/
                    var cvn = iccContainer.IssuerApplicationData.Substring(2, 2);
                    if (cvn == "10" || cvn == "11")
                    {
                        schemeId = 1;
                        arqcVerifyAndArpcGenerateForEmv311Response = hsmProcessor.ArqcVerifyAndArpcGenerateForEmv311(operationMode, schemeId, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter /*atc*/, iccContainer.UnpredictableNumber, transactionData, iccContainer.ApplicationCryptogram/*arqc*/, arc, null, null);
                    }
                    else
                    {
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseMessage = "Unknown Scheme Id";
                    }

                    break;
                case "A000000025": //American Express
                    transactionData = string.Concat(iccContainer.TransactionAmountOrAmountAuthorized,
                        iccContainer.AmountOther, iccContainer.TerminalCountryCode, iccContainer.TvrOrg,
                        iccContainer.TransactionCurrencyCode, iccContainer.TransactionDate, iccContainer.TransactionType,
                        iccContainer.UnpredictableNumber, iccContainer.AppInterchangeProfileOrg,
                        iccContainer.ApplicationTransactionCounter, iccContainer.IssuerApplicationData.Substring(6, 7));/*cvr*/
                    var cvnAmex = iccContainer.IssuerApplicationData.Substring(4, 2);
                    if (cvnAmex == "01")
                    {
                        schemeId = 2;
                        arqcVerifyAndArpcGenerateForEmv311Response = hsmProcessor.ArqcVerifyAndArpcGenerateForEmv311(operationMode, schemeId, cardData.PANANDPANSEQNO, iccContainer.ApplicationTransactionCounter /*atc*/, iccContainer.UnpredictableNumber, transactionData, iccContainer.ApplicationCryptogram/*arqc*/, arc, null, null);
                    }
                    else
                    {
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                        arqcVerifyAndArpcGenerateForEmv311Response.ResponseMessage = "Unknown Scheme Id";
                    }

                    break;
                default:
                    arqcVerifyAndArpcGenerateForEmv311Response.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
                    arqcVerifyAndArpcGenerateForEmv311Response.ResponseMessage = "Unknown Scheme Id";
                    break;
            }

            return arqcVerifyAndArpcGenerateForEmv311Response;
        }

        public ServiceEntityResponse<HsmResponses> GeneratePvvWithCurrentPinBlock(CardDataDto cardData, byte[] currentPinBlock, string pan, string currentPvv, byte[] newPinblock)
        {
            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);

            #region GENERATE PVV

            var serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv = hsmProcessor.PinChangeWithCurrentPinBlock(currentPinBlock, pan, currentPvv, newPinblock);

            return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;

            #endregion GENERATE PVV
        }

        public ServiceEntityResponse<HsmResponses> TranslatePinZpkToLmkAndGeneratePvv(int enigmaMainKeyId, string pan, byte[] newPinblock)
        {
            var hsmProcessor = new HsmProcessor(enigmaMainKeyId);

            #region TRANSLATE PIN ZPK TO LMK

            var serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv = hsmProcessor.TranslatePinZpktoLmk(newPinblock, pan);

            if (serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
            {
                return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;
            }

            #endregion TRANSLATE PIN ZPK TO LMK

            #region GENERATE PVV

            var pvki = ConfigurationManager.AppSettings["Pvki"];

            serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv = hsmProcessor.PinChangeWithoutCurrentPinBlock(pan, pvki, serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.EntityData.EPinLmk);

            return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;

            #endregion GENERATE PVV
        }

        public ServiceEntityResponse<HsmResponses> TranslatePinTpkToLmkAndGeneratePvv(int enigmaMainKeyId, string pan, byte[] newPinblock)
        {
            var hsmProcessor = new HsmProcessor(enigmaMainKeyId);

            #region TRANSLATE PIN TPK TO LMK

            var serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv = hsmProcessor.TranslatePinTpktoLmk(newPinblock, pan);

            if (serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
            {
                return serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv;
            }

            #endregion TRANSLATE PIN TPK TO LMK

            #region GENERATE PVV

            var pvki = ConfigurationManager.AppSettings["Pvki"];

            serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv = hsmProcessor.PinChangeWithoutCurrentPinBlock(pan, pvki, serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.EntityData.EPinLmk);

            return serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv;

            #endregion GENERATE PVV
        }

        //public ServiceEntityResponse<HsmResponses> TranslatePinZpkToLmkAndGeneratePvvWithCurrentPinBlock(byte[] currentPinBlock,string pan, string currentPvv,  byte[] newPinblock)
        //{
        //    var hsmProcessor = new HsmProcessor();

        //    #region TRANSLATE PIN ZPK TO LMK

        //    var serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv = hsmProcessor.TranslatePinZpktoLmk(newPinblock, pan);

        //    if (serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.ResponseCode != HsmResponseCodes.TranslatePinzpklmk.NoError) /*Internal Error Code Translate*/
        //    {
        //        serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.ResponseCode = ResponseCodes.DoNotHonor;
        //        return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;
        //    }

        //    #endregion TRANSLATE PIN ZPK TO LMK

        //    #region GENERATE PVV

        //    var pvki = ConfigurationManager.AppSettings["Pvki"];

        //    serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv = hsmProcessor.PinChangeWithCurrentPinBlock(currentPinBlock, pan, currentPvv, serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.EntityData.EPinLmk);

        //    if (serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.ResponseCode == HsmResponseCodes.GenerateAvisapvv.NoError)
        //        return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;

        //    serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv.ResponseCode = ResponseCodes.DoNotHonor;

        //    return serviceEntityResponseForTranslatePinZpkToLmkAndGeneratePvv;

        //    #endregion GENERATE PVV
        //}



        //public ServiceEntityResponse<HsmResponses> TranslatePinTpkToLmkAndGeneratePvvWithCurrentPinBlock(byte[] currentPinBlock, string pan, string currentPvv, byte[] newPinblock) /*With Current PinBlock*/
        //{
        //    var hsmProcessor = new HsmProcessor();

        //    #region TRANSLATE PIN TPK TO LMK

        //    var serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv = hsmProcessor.TranslatePinTpktoLmk(newPinblock, pan);

        //    if (serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseCode != HsmResponseCodes.TranslatePintpklmk.NoError) /*Internal Error Code Translate*/
        //    {
        //        serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseCode = ResponseCodes.DoNotHonor;
        //        serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseMessage = "Do Not Honor";
        //        return serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv;
        //    }

        //    #endregion TRANSLATE PIN TPK TO LMK

        //    #region GENERATE PVV

        //    var pvki = ConfigurationManager.AppSettings["Pvki"];

        //    serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv = hsmProcessor.PinChangeWithCurrentPinBlock(currentPinBlock,pan, currentPvv, serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.EntityData.EPinLmk);

        //    if (serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseCode == HsmResponseCodes.GenerateAvisapvv.NoError)
        //        return serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv;
        //    serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv.ResponseCode = ResponseCodes.DoNotHonor;
        //    return serviceEntityResponseForTranslatePinTpkToLmkAndGeneratePvv;

        //    #endregion GENERATE PVV
        //}

        public ServiceEntityResponse<HsmResponses> VerifyCvi1(CardDataDto cardData, string cvv)
        {
            var serviceEntityResponseForVerifyCvi1 = CheckRequiredField("VerifyCvi1", null, cardData, null, cvv, null);
            if (serviceEntityResponseForVerifyCvi1.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return serviceEntityResponseForVerifyCvi1;

            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            serviceEntityResponseForVerifyCvi1 = hsmProcessor.VerifyCVVorCVC(cvv, cardData.Card.CARDNO, cardData.Card.EXPIRYDATE.ToString("yyMM"), cardData.Cardproduct.SERVICE_CODE);
            if (serviceEntityResponseForVerifyCvi1.ResponseCode == ResponseCodesInternal.CVV_CVC_VERIFICATION_FAILURE)
            {
                serviceEntityResponseForVerifyCvi1.ResponseCode = ResponseCodesInternal.CVV1_VERIFICATION_FAILED;
            }
            return serviceEntityResponseForVerifyCvi1;
        }

        public ServiceEntityResponse<HsmResponses> VerifyCvi2(CardDataDto cardData, string cvv)
        {
            var serviceEntityResponseForVerifyCvi2 = CheckRequiredField("VerifyCvi2", null, cardData, null, cvv, null);
            if (serviceEntityResponseForVerifyCvi2.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return serviceEntityResponseForVerifyCvi2;

            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            const string serviceCode = "000";// service code will be "000" for cvv2 or cvc2 verify
            serviceEntityResponseForVerifyCvi2 = hsmProcessor.VerifyCVVorCVC(cvv, cardData.Card.CARDNO, cardData.Card.EXPIRYDATE.ToString("yyMM"), serviceCode);
            if (serviceEntityResponseForVerifyCvi2.ResponseCode == ResponseCodesInternal.CVV_CVC_VERIFICATION_FAILURE)
            {
                serviceEntityResponseForVerifyCvi2.ResponseCode = ResponseCodesInternal.CVV2_VERIFICATION_FAILED;
            }
            return serviceEntityResponseForVerifyCvi2;
        }

        public ServiceEntityResponse<HsmResponses> VerifyiCvv(CardDataDto cardData, string cvv)
        {
            var serviceEntityResponseForVerifyiCvv = CheckRequiredField("VerifyiCvv", null, cardData, null, cvv, null);
            if (serviceEntityResponseForVerifyiCvv.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return serviceEntityResponseForVerifyiCvv;

            var hsmProcessor = new HsmProcessor(cardData.Cardproduct.ENIGMA_MAIN_KEY_ID);
            const string serviceCode = "999";// service code will be "000" for cvv2 or cvc2 verify
            serviceEntityResponseForVerifyiCvv = hsmProcessor.VerifyCVVorCVC(cvv, cardData.Card.CARDNO, cardData.Card.EXPIRYDATE.ToString("yyMM"), serviceCode);
            if (serviceEntityResponseForVerifyiCvv.ResponseCode == ResponseCodesInternal.CVV_CVC_VERIFICATION_FAILURE)
            {
                serviceEntityResponseForVerifyiCvv.ResponseCode = ResponseCodesInternal.iCVV_VERIFICATION_FAILED;
            }
            return serviceEntityResponseForVerifyiCvv;
        }

        public ServiceEntityResponse<HsmResponses> IWKImport(string encKeyZMK, bool useAtallaVAriant)
        {
            var IWKImportResponse = CheckRequiredField("IWKImport", null, null, null, null, encKeyZMK);
            if (IWKImportResponse.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return IWKImportResponse;

            var incomingKCV = encKeyZMK.Substring(32, 4);

            var hsmProcessor = new HsmProcessor();
            IWKImportResponse = hsmProcessor.ImportKey(encKeyZMK.Substring(0, 32), useAtallaVAriant);

            if (IWKImportResponse.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                return IWKImportResponse;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                var serviceEntityResponseDefaultEnigmaKey = unitOfWork.TransactionRepository.GetDefaultEnigmaKeyByKeyType((int)EnigmaDefaultKeyTypes.PEK_IWK);
                if (serviceEntityResponseDefaultEnigmaKey.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                {
                    IWKImportResponse.ResponseCode = serviceEntityResponseDefaultEnigmaKey.ResponseCode;
                    return IWKImportResponse;
                }
                if (serviceEntityResponseDefaultEnigmaKey.ResponseCode == ResponseCodesInternal.SUCCESSFUL && IWKImportResponse.EntityData.KCV.Substring(0, 4) == incomingKCV)
                {
                    serviceEntityResponseDefaultEnigmaKey.EntityData.DOUBLEKEYLMK = IWKImportResponse.EntityData.KeyUnderLmk;
                    serviceEntityResponseDefaultEnigmaKey.EntityData.DOUBLEKEYCV = IWKImportResponse.EntityData.KCV;
                    serviceEntityResponseDefaultEnigmaKey.EntityData.UPDATEDATE = DateTime.Now;
                    var servicePrimitiveResponse = unitOfWork.TransactionRepository.UpdateEnigmaDefaultKey(serviceEntityResponseDefaultEnigmaKey.EntityData);
                    if (servicePrimitiveResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    {
                        var enigmaDefaultKeyLog = new ENIGMA_DEFAULT_KEYS_LOG
                        {
                            KEY_TYPE = serviceEntityResponseDefaultEnigmaKey.EntityData.KEY_TYPE,
                            NAME = serviceEntityResponseDefaultEnigmaKey.EntityData.NAME,
                            DESCRIPTION = serviceEntityResponseDefaultEnigmaKey.EntityData.DESCRIPTION,
                            KEYLMK = serviceEntityResponseDefaultEnigmaKey.EntityData.KEYLMK,
                            KEYCV = serviceEntityResponseDefaultEnigmaKey.EntityData.KEYCV,
                            DOUBLEKEYLMK = serviceEntityResponseDefaultEnigmaKey.EntityData.DOUBLEKEYLMK,
                            KEYPAIR = serviceEntityResponseDefaultEnigmaKey.EntityData.KEYPAIR,
                            KEYVARIANT = serviceEntityResponseDefaultEnigmaKey.EntityData.KEYVARIANT
                        };

                        unitOfWork.TransactionRepository.LogEnigmaPreviousDefaultKey(enigmaDefaultKeyLog);
                    }
                    IWKImportResponse.ResponseCode = servicePrimitiveResponse.ResponseCode;
                }
                else
                {
                    IWKImportResponse.ResponseCode = ResponseCodesInternal.UNRECOGNISED_SCHEME_VERSION_ID_OR_KEY_DERIVATION_METHOD;
                }
            }

            return IWKImportResponse;
        }

        //public ServicePrimitiveResponse VerifydCVV(IccContainer iccContainer, CardDataDto cardData, string dCvv, string ivcvc3, string trackData, string cvc3)
        //{
        //    var VerifydCVVResponse = new ServicePrimitiveResponse();
        //    var hsmProcessor = new HsmProcessor(cardData.Cardtype.ENIGMA_MAIN_KEY_ID);
        //    int schemeId;
        //    int version;
        //    switch (iccContainer.DedicatedFileName.Substring(0, 10)) //Define Card Type (Application Identifiers (AID))
        //    {
        //        case "A000000003": //Visa International
        //        case "A000000098": //Visa USA
        //            schemeId = 0;
        //            version = 0;
        //            VerifydCVVResponse = hsmProcessor.VerifyDynamicCVVorCVC(schemeId, version, cardData.Card.CARDNO, iccContainer.PanSequnceNumber, cardData.Card.EXPIRYDATE.ToString("yyMM"), cardData.Cardtype.CODE.ToString(), iccContainer.ApplicationTransactionCounter, dCvv, ivcvc3, trackData, iccContainer.UnpredictableNumber, cvc3);
        //            break;
        //        case "A000000004": //Mastercard International
        //            schemeId = 1;
        //            version = 0; //Dökümana bak sor
        //            VerifydCVVResponse = hsmProcessor.VerifyDynamicCVVorCVC(schemeId, version, cardData.Card.CARDNO, iccContainer.PanSequnceNumber, cardData.Card.EXPIRYDATE.ToString("yyMM"), cardData.Cardtype.CODE.ToString(), iccContainer.ApplicationTransactionCounter, dCvv, ivcvc3, trackData, iccContainer.UnpredictableNumber, cvc3);
        //            break;
        //        case "A000000025": //American Express
        //            schemeId = 2;
        //            version = 0;
        //            VerifydCVVResponse = hsmProcessor.VerifyDynamicCVVorCVC(schemeId, version, cardData.Card.CARDNO, iccContainer.PanSequnceNumber, cardData.Card.EXPIRYDATE.ToString("yyMM"), cardData.Cardtype.CODE.ToString(), iccContainer.ApplicationTransactionCounter, dCvv, ivcvc3, trackData, iccContainer.UnpredictableNumber, cvc3);
        //            break;
        //        default:
        //            VerifydCVVResponse.ResponseCode = ResponseCodesInternal.UNKNOWN_SCHEME_ID;
        //            VerifydCVVResponse.ResponseMessage = "Unknown Scheme Id";
        //            break;
        //    }

        //    return VerifydCVVResponse;
        //}

        private ServiceEntityResponse<HsmResponses> CheckRequiredField(string methodName, IccContainer iccContainer, CardDataDto cardData, string pinBlock, string cvv, string encKeyZMK)
        {
            ServiceEntityResponse<HsmResponses> entityResponse = new ServiceEntityResponse<HsmResponses>
            {
                ResponseCode = ResponseCodesInternal.SUCCESSFUL
            };

            switch (methodName)
            {
                case "VerifyArqcAndGenerateArpc":
                    if (iccContainer == null)
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_FIELD55;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.DedicatedFileName) && iccContainer.DedicatedFileName.Length < 10)
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_84;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TransactionAmountOrAmountAuthorized))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F02;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.AmountOther))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F03;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TerminalCountryCode))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F1A;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TvrOrg))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_95;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TransactionCurrencyCode))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_5F2A;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TransactionDate))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9A;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.TransactionType))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9C;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.UnpredictableNumber))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F37;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.AppInterchangeProfileOrg))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_82;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.ApplicationTransactionCounter))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F36;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.IssuerApplicationData))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F10;
                        return entityResponse;
                    }
                    //if (string.IsNullOrEmpty(cardData.PANANDPANSEQNO))
                    //{
                    //    entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_FIELD106;
                    //    return entityResponse;
                    //}
                    if (string.IsNullOrEmpty(iccContainer.ApplicationCryptogram))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F26;
                        return entityResponse;
                    }
                    break;
                case "GenerateSecureMessage":
                    if (iccContainer == null)
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_FIELD55;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.DedicatedFileName) && iccContainer.DedicatedFileName.Length < 10)
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_84;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.ApplicationTransactionCounter))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F36;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.ApplicationCryptogram))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F26;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(iccContainer.IssuerApplicationData))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_9F10;
                        return entityResponse;
                    }
                    //if (string.IsNullOrEmpty(cardData.PANANDPANSEQNO))
                    //{
                    //    entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_FIELD106;
                    //    return entityResponse;
                    //}
                    if (string.IsNullOrEmpty(iccContainer.SecondaryPinBlock))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_ICC_TAG_C0;
                        return entityResponse;
                    }
                    break;
                case "PinInquiry":
                    if (string.IsNullOrEmpty(cardData.Card.CARDNO))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.CARDNO_IN_FIELD2_TRACK2_EMPTY;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(pinBlock))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_FIELD52;
                        entityResponse.MissingField = 52;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.PVV))
                    {
                        throw new System.Exception("PinInquiry method PVV is empty in DB for Cardno :" + cardData.Card.CARDNO);
                    }
                    break;
                case "VerifyCvi1":
                    if (string.IsNullOrEmpty(cvv))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_CVV;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.CARDNO))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.CARDNO_IN_FIELD2_TRACK2_EMPTY;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.EXPIRYDATE.ToString("yyMM")))
                    {
                        throw new System.Exception("VerifyCvi1 method EXPIRYDATE is empty in DB for Cardno :" + cardData.Card.CARDNO);
                    }
                    if (string.IsNullOrEmpty(cardData.Cardproduct.SERVICE_CODE))
                    {
                        throw new System.Exception("VerifyCvi1 method SERVICE_CODE is empty in DB for Cardno :" + cardData.Card.CARDNO);
                    }
                    break;
                case "VerifyCvi2":
                    if (string.IsNullOrEmpty(cvv))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_CVV2_DATA_IN_FIELD123;
                        entityResponse.MissingField = 123;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.CARDNO))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.CARDNO_IN_FIELD2_TRACK2_EMPTY;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.EXPIRYDATE.ToString("yyMM")))
                    {
                        throw new System.Exception("VerifyCvi2 method EXPIRYDATE is empty in DB for Cardno :" + cardData.Card.CARDNO);
                    }
                    break;

                case "VerifyiCvv":
                    if (string.IsNullOrEmpty(cvv))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.MISSING_DATA_CVV;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.CARDNO))
                    {
                        entityResponse.ResponseCode = ResponseCodesInternal.CARDNO_IN_FIELD2_TRACK2_EMPTY;
                        entityResponse.MissingField = 35;
                        return entityResponse;
                    }
                    if (string.IsNullOrEmpty(cardData.Card.EXPIRYDATE.ToString("yyMM")))
                    {
                        throw new System.Exception("VerifyiCvv method EXPIRYDATE is empty in DB for Cardno :" + cardData.Card.CARDNO);
                    }
                    break;

                case "IWKImport":
                    if (string.IsNullOrEmpty(encKeyZMK))
                        throw new System.Exception("IWKImport method encKeyZMK is empty");
                    if (encKeyZMK.Length < 36)
                        throw new System.Exception("IWKImport method encKeyZMK data lenght is wrong");
                    break;
            }
            return entityResponse;
        }
    }
}