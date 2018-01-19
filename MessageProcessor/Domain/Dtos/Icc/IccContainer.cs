using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class IccContainer
    {
        private readonly Tlv _tlvParser;
        private string _issuerTemplate1;
        private string _issuerTemplate2;

        public IccContainer()
        {
            _tlvParser = new Tlv();
        }

        public IccContainer(byte[] encodedTlv)
        {
            _tlvParser = new Tlv();

            _tlvParser.ParseEmv(encodedTlv);
            List<TlvObject> tlvObjects = _tlvParser.ObjectList;

            if (tlvObjects.Any(t => t.TagStr == "71"))
            {
                TlvObject issuerScriptTemplate1 = tlvObjects.FirstOrDefault(t => t.TagStr == "71");
                if (issuerScriptTemplate1 != null)
                    IssuerScriptTemplate1 = issuerScriptTemplate1.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "72"))
            {
                TlvObject issuerScriptTemplate2 = tlvObjects.FirstOrDefault(t => t.TagStr == "72");
                if (issuerScriptTemplate2 != null)
                    IssuerScriptTemplate2 = issuerScriptTemplate2.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "82"))
            {
                TlvObject applicationInterchangeProfile = tlvObjects.FirstOrDefault(t => t.TagStr == "82");
                if (applicationInterchangeProfile != null)
                {
                    byte[] applicationInterchangeProfileData = applicationInterchangeProfile.Value;

                    AppInterchangeProfileOrg = MessageParserHelper.ByteArrayToHexString(applicationInterchangeProfileData, false);

                    bool[] approfile1 = Convert.ToString(applicationInterchangeProfileData[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] approfile2 = Convert.ToString(applicationInterchangeProfileData[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                    ApplicationInterchangeProfile = new ApplicationInterchangeProfile
                    {
                        CdaSupported = approfile1[0],
                        IssuerAuthenticationIsSupported = approfile1[2],
                        TerminalRiskManagementIsToBePerformed = approfile1[3],
                        CardholderVerificationIsSupported = approfile1[4],
                        DdaSupported = approfile1[5],
                        SdaSupported = approfile1[6],
                        RfuByTheEmvContactlessSpecifications = approfile2[7],
                        OrgAppInterchangeProfile = AppInterchangeProfileOrg
                    };
                }
            }
            if (tlvObjects.Any(t => t.TagStr == "84"))
            {
                TlvObject dedicatedFileName = tlvObjects.FirstOrDefault(t => t.TagStr == "84");
                if (dedicatedFileName != null)
                    DedicatedFileName = dedicatedFileName.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "91"))
            {
                TlvObject issuerAuthenticationData = tlvObjects.FirstOrDefault(t => t.TagStr == "91");
                if (issuerAuthenticationData != null)
                    IssuerAuthenticationData = issuerAuthenticationData.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "95"))
            {
                TlvObject terminalVerificationResults = tlvObjects.FirstOrDefault(t => t.TagStr == "95");
                if (terminalVerificationResults != null)
                {
                    byte[] tvrData = terminalVerificationResults.Value;
                    TvrOrg = MessageParserHelper.ByteArrayToHexString(tvrData, false);
                    bool[] tvr1 = Convert.ToString(tvrData[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tvr2 = Convert.ToString(tvrData[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tvr3 = Convert.ToString(tvrData[2], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tvr4 = Convert.ToString(tvrData[3], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tvr5 = Convert.ToString(tvrData[4], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                    TerminalVerificationResult = new Tvr
                    {
                        CdaFailed = tvr1[2],
                        DdaFailed = tvr1[3],
                        CardAppearsOnTerminalExceptionFile = tvr1[4],
                        IccDataMissing = tvr1[5],
                        SdaFailed = tvr1[6],
                        OfflineDataAuthenticationWasNotPerformed = tvr1[7],
                        RequestedServiceNotAllowedForCardProduct = tvr2[4],
                        ApplicationNotYetEffective = tvr2[5],
                        ExpiredApplication = tvr2[6],
                        IccAndTerminalHaveDifferentApplicationVersions = tvr2[7],
                        OnlinePinEntered = tvr3[2],
                        PinEntryRequiredPiNpadPresentButPinWasNotEntered = tvr3[3],
                        PinEntryRequiredAndPiNpadNotPresentOrNotWorking = tvr3[4],
                        PinTryLimitExceeded = tvr3[5],
                        UnrecognisedCvm = tvr3[6],
                        CardholderVerificationWasNotSuccessful = tvr3[7],
                        MerchantForcedTransactionOnline = tvr4[3],
                        TransactionSelectedRandomlyForOnlineProcessing = tvr4[4],
                        UpperConsecutiveOfflineLimitExceeded = tvr4[5],
                        LowerConsecutiveOfflineLimitExceeded = tvr4[6],
                        TransactionExceedsFloorLimit = tvr4[7],
                        ScriptProcessingFailedAfterFinalGenerateAc = tvr5[4],
                        ScriptProcessingFailedBeforeFinalGenerateAc = tvr5[5],
                        IssuerAuthenticationFailed = tvr5[6],
                        DefaultTdolUsed = tvr5[7],
                        OrgTvr = TvrOrg
                    };
                }
            }

            if (tlvObjects.Any(t => t.TagStr == "9A"))
            {
                TlvObject transactionDate = tlvObjects.FirstOrDefault(t => t.TagStr == "9A");
                if (transactionDate != null)
                    TransactionDate = transactionDate.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9C"))
            {
                TlvObject transactionType = tlvObjects.FirstOrDefault(t => t.TagStr == "9C");
                if (transactionType != null)
                    TransactionType = transactionType.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "C0"))
            {
                TlvObject secondaryPinBlock = tlvObjects.FirstOrDefault(t => t.TagStr == "C0");
                if (secondaryPinBlock != null)
                    SecondaryPinBlock = secondaryPinBlock.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "5F2A"))
            {
                TlvObject transactionCurrencyCode = tlvObjects.FirstOrDefault(t => t.TagStr == "5F2A");
                if (transactionCurrencyCode != null)
                    TransactionCurrencyCode = transactionCurrencyCode.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "5F34"))
            {
                TlvObject panSequenceNumber = tlvObjects.FirstOrDefault(t => t.TagStr == "5F34");
                if (panSequenceNumber != null)
                    PanSequnceNumber = panSequenceNumber.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F02"))
            {
                TlvObject transactionAmountOrAmountAuthorized = tlvObjects.FirstOrDefault(t => t.TagStr == "9F02");
                if (transactionAmountOrAmountAuthorized != null)
                    TransactionAmountOrAmountAuthorized = transactionAmountOrAmountAuthorized.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F03"))
            {
                TlvObject amountOther = tlvObjects.FirstOrDefault(t => t.TagStr == "9F03");
                if (amountOther != null)
                    AmountOther = amountOther.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F06"))
            {
                TlvObject applicationIdentifierTerminal = tlvObjects.FirstOrDefault(t => t.TagStr == "9F06");
                if (applicationIdentifierTerminal != null)
                    ApplicationIdentifierTerminal = applicationIdentifierTerminal.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F09"))
            {
                TlvObject terminalApplicationVersionNumber = tlvObjects.FirstOrDefault(t => t.TagStr == "9F09");
                if (terminalApplicationVersionNumber != null)
                    TerminalApplicationVersionNumber = terminalApplicationVersionNumber.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F10"))
            {
                TlvObject issuerApplicationData = tlvObjects.FirstOrDefault(t => t.TagStr == "9F10");
                if (issuerApplicationData != null)
                    IssuerApplicationData = issuerApplicationData.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F1A"))
            {
                TlvObject terminalCountrtCode = tlvObjects.FirstOrDefault(t => t.TagStr == "9F1A");
                if (terminalCountrtCode != null)
                    TerminalCountryCode = terminalCountrtCode.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F1E"))
            {
                TlvObject interfaceDeviceSerialNumber = tlvObjects.FirstOrDefault(t => t.TagStr == "9F1E");
                if (interfaceDeviceSerialNumber != null)
                    InterfaceDeviceSerialNumber = interfaceDeviceSerialNumber.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F26"))
            {
                TlvObject applicationCrytogram = tlvObjects.FirstOrDefault(t => t.TagStr == "9F26");
                if (applicationCrytogram != null)
                    ApplicationCryptogram = applicationCrytogram.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F27"))
            {
                TlvObject cryptogramInformationData = tlvObjects.FirstOrDefault(t => t.TagStr == "9F27");
                if (cryptogramInformationData != null)
                    CryptogramInformationData = cryptogramInformationData.ValueStr;
            }

            int isOfflineRequest;
            int.TryParse(CryptogramInformationData, NumberStyles.HexNumber, new CultureInfo("en-US"), out isOfflineRequest);
            //IsOffline = isOfflineRequest <= 40; // 40:Offline, 80:Online
            switch (isOfflineRequest)
            {
                case 80:
                    IsOffline = false;
                    break;
                case 40:
                    IsOffline = true;
                    break;
            }


            if (tlvObjects.Any(t => t.TagStr == "9F33"))
            {
                TlvObject terminalCapabilies = tlvObjects.FirstOrDefault(t => t.TagStr == "9F33");
                if (terminalCapabilies != null)
                {
                    byte[] terminalCapability = terminalCapabilies.Value;
                    TerminalCapabilitiesOrg = MessageParserHelper.ByteArrayToHexString(terminalCapability, false);
                    bool[] tc1 = Convert.ToString(terminalCapability[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tc2 = Convert.ToString(terminalCapability[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                    bool[] tc3 = Convert.ToString(terminalCapability[2], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                    TerminalCapabilities = new TerminalCapability
                    {
                        IcWithContacts = tc1[5],
                        MagneticStripe = tc1[6],
                        ManualKeyEntry = tc1[7],
                        NoCvmRequired = tc2[3],
                        EncipheredPiNforOfflineVerification = tc2[4],
                        SignaturePaper = tc2[5],
                        EncipheredPiNforOnlineVerification = tc2[6],
                        PlaintextPiNforIccVerification = tc2[7],
                        CardCapture = tc3[5],
                        OrgTerminalCapabilities = TerminalCapabilitiesOrg
                    };
                }
            }

            if (tlvObjects.Any(t => t.TagStr == "9F34"))
            {
                TlvObject cardHolderVerificationMethod = tlvObjects.FirstOrDefault(t => t.TagStr == "9F34");
                if (cardHolderVerificationMethod != null)
                {
                    byte[] cvmData = cardHolderVerificationMethod.Value;
                    if (cvmData.Length > 0)
                    {
                        CvmOrg = MessageParserHelper.ByteArrayToHexString(cvmData, false);
                        Cvm cvm = new Cvm();
                        string cvm1 = Convert.ToString(cvmData[0], 2).PadLeft(8, '0');
                        if (cvm1.Substring(1, 1) == "0")
                        {
                            //Fail cardholder verification if this CVM is unsuccessful
                            cvm.CvmSuccessful = false;
                        }
                        else
                        {
                            cvm.CvmSuccessful = true;

                            switch (cvm1.Substring(2, 6))
                            {
                                case CvmRule.EncipheredPinVerificationPerformedByIcc:
                                    cvm.CvmRule = CvmRuleEnum.EncipheredPinVerificationPerformedByIcc;
                                    break;
                                case CvmRule.EncipheredPinVerificationPerformedByIccAndSignature:
                                    cvm.CvmRule = CvmRuleEnum.EncipheredPinVerificationPerformedByIccAndSignature;
                                    break;
                                case CvmRule.EncipheredPinVerifiedOnline:
                                    cvm.CvmRule = CvmRuleEnum.EncipheredPinVerifiedOnline;
                                    break;
                                case CvmRule.FailCvmProcessing:
                                    cvm.CvmRule = CvmRuleEnum.FailCvmProcessing;
                                    break;
                                case CvmRule.NoCvmRequired:
                                    cvm.CvmRule = CvmRuleEnum.NoCvmRequired;
                                    break;
                                case CvmRule.PlaintextPinVerificationPerformedByIcc:
                                    cvm.CvmRule = CvmRuleEnum.PlaintextPinVerificationPerformedByIcc;
                                    break;
                                case CvmRule.PlaintextPinVerificationPerformedByIccAndSignature:
                                    cvm.CvmRule = CvmRuleEnum.PlaintextPinVerificationPerformedByIccAndSignature;
                                    break;
                                case CvmRule.SignaturePaper:
                                    cvm.CvmRule = CvmRuleEnum.SignaturePaper;
                                    break;
                                case CvmRule.ThisValueIsNotAvailableForUse:
                                    cvm.CvmRule = CvmRuleEnum.ThisValueIsNotAvailableForUse;
                                    break;
                                default:
                                    cvm.CvmRule = CvmRuleEnum.Other;
                                    break;
                            }
                        }
                        cvm.CvmCondition = (CvmCondition)cvmData[1];
                        cvm.CvmResult = (CvmResult)cvmData[2];
                    }
                }
            }

            if (tlvObjects.Any(t => t.TagStr == "9F35"))
            {
                TlvObject terminalType = tlvObjects.FirstOrDefault(t => t.TagStr == "9F35");
                if (terminalType != null)
                {
                    byte[] terminalTypedata = terminalType.Value;
                    TerminalType = new TerminalType
                    {
                        TerminalTypeValue = (TerminalTypeIcc)terminalType.Value[0],
                        OrgTerminalType = MessageParserHelper.ByteArrayToHexString(terminalTypedata, false)
                    };
                }
            }

            if (tlvObjects.Any(t => t.TagStr == "9F36"))
            {
                TlvObject applicationTransactionCounter = tlvObjects.FirstOrDefault(t => t.TagStr == "9F36");
                if (applicationTransactionCounter != null)
                    ApplicationTransactionCounter = applicationTransactionCounter.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F37"))
            {
                TlvObject unpredictableNumber = tlvObjects.FirstOrDefault(t => t.TagStr == "9F37");
                if (unpredictableNumber != null)
                    UnpredictableNumber = unpredictableNumber.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F41"))
            {
                TlvObject transactionSequenceCounter = tlvObjects.FirstOrDefault(t => t.TagStr == "9F41");
                if (transactionSequenceCounter != null)
                    TransactionSequenceNumber = transactionSequenceCounter.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F53"))
            {
                TlvObject transactionCategoryCode = tlvObjects.FirstOrDefault(t => t.TagStr == "9F53");
                if (transactionCategoryCode != null)
                    TransactionCategoryCode = transactionCategoryCode.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F5B"))
            {
                TlvObject issuerScriptResults = tlvObjects.FirstOrDefault(t => t.TagStr == "9F5B");
                if (issuerScriptResults != null)
                    IssuerScriptResults = issuerScriptResults.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F6E"))
            {
                TlvObject formFactorIndicator = tlvObjects.FirstOrDefault(t => t.TagStr == "9F6E");
                if (formFactorIndicator != null)
                    FormFactorIndicator = formFactorIndicator.ValueStr;
            }

            if (tlvObjects.Any(t => t.TagStr == "9F7C"))
            {
                TlvObject customerExclusiveData = tlvObjects.FirstOrDefault(t => t.TagStr == "9F7C");
                if (customerExclusiveData != null)
                    CustomerExclusiveData = customerExclusiveData.ValueStr;
            }

            IccData = MessageParserHelper.ByteArrayToHexString(encodedTlv, false);
        }

        [IccTag(Tag = "71", MinLength = 1, MaxLength = 127, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Response)]
        public string IssuerScriptTemplate1
        {
            get
            {
                return _issuerTemplate1;
            }
            private set
            {
                _issuerTemplate1 += value;
            }
        }

        [IccTag(Tag = "72", MinLength = 1, MaxLength = 127, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Response)]
        public string IssuerScriptTemplate2
        {
            get
            {
                return _issuerTemplate2;
            }
            private set
            {
                _issuerTemplate2 += value;
            }
        }

        [IccTag(Tag = "8A", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Response)]
        public string AuthorisatioCode
        {
            get
            {
                return getTagValue(IccTag.AuthorisatioCode);
            }
            private set { }
        }

        [IccTag(Tag = "82", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Response)]
        public ApplicationInterchangeProfile ApplicationInterchangeProfile
        {
            get
            {
                if (_tlvParser.ObjectList.Any(t => t.TagStr == IccTag.ApplicationInterchangeProfile))
                {
                    TlvObject tlvObject = _tlvParser.ObjectList.FirstOrDefault(t => t.TagStr == IccTag.ApplicationInterchangeProfile);
                    if (tlvObject != null)
                    {
                        byte[] applicationInterchangeProfileData = tlvObject.Value;

                        AppInterchangeProfileOrg = MessageParserHelper.ByteArrayToHexString(applicationInterchangeProfileData, false);

                        bool[] approfile1 = Convert.ToString(applicationInterchangeProfileData[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] approfile2 = Convert.ToString(applicationInterchangeProfileData[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                        return ApplicationInterchangeProfile = new ApplicationInterchangeProfile
                        {
                            CdaSupported = approfile1[0],
                            IssuerAuthenticationIsSupported = approfile1[2],
                            TerminalRiskManagementIsToBePerformed = approfile1[3],
                            CardholderVerificationIsSupported = approfile1[4],
                            DdaSupported = approfile1[5],
                            SdaSupported = approfile1[6],
                            RfuByTheEmvContactlessSpecifications = approfile2[7],
                            OrgAppInterchangeProfile = AppInterchangeProfileOrg
                        };
                    }
                }
                return null;
            }
            private set { }
        }

        [IccTag(Tag = "84", MinLength = 5, MaxLength = 16, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Response)]
        public string DedicatedFileName
        {
            get
            {
                return getTagValue(IccTag.DedicatedFileName);
            }
            private set { }
        }

        /// <summary>
        /// ICC ARPC
        /// </summary>
        [IccTag(Tag = "91", MinLength = 8, MaxLength = 16, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Response)]
        public string IssuerAuthenticationData
        {
            get
            {
                return getTagValue(IccTag.IssuerAuthenticationData);
            }
            private set { }
        }

        /// <summary>
        /// ICC TVR
        /// </summary>
        [IccTag(Tag = "95", MinLength = 5, MaxLength = 5, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public Tvr TerminalVerificationResult
        {
            get
            {
                if (_tlvParser.ObjectList.Any(t => t.TagStr == IccTag.TerminalVerificationResult))
                {
                    TlvObject tlvObject = _tlvParser.ObjectList.FirstOrDefault(t => t.TagStr == IccTag.TerminalVerificationResult);
                    if (tlvObject != null)
                    {
                        byte[] tvrData = tlvObject.Value;
                        TvrOrg = MessageParserHelper.ByteArrayToHexString(tvrData, false);
                        bool[] tvr1 = Convert.ToString(tvrData[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tvr2 = Convert.ToString(tvrData[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tvr3 = Convert.ToString(tvrData[2], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tvr4 = Convert.ToString(tvrData[3], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tvr5 = Convert.ToString(tvrData[4], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                        return TerminalVerificationResult = new Tvr
                        {
                            CdaFailed = tvr1[2],
                            DdaFailed = tvr1[3],
                            CardAppearsOnTerminalExceptionFile = tvr1[4],
                            IccDataMissing = tvr1[5],
                            SdaFailed = tvr1[6],
                            OfflineDataAuthenticationWasNotPerformed = tvr1[7],
                            RequestedServiceNotAllowedForCardProduct = tvr2[4],
                            ApplicationNotYetEffective = tvr2[5],
                            ExpiredApplication = tvr2[6],
                            IccAndTerminalHaveDifferentApplicationVersions = tvr2[7],
                            OnlinePinEntered = tvr3[2],
                            PinEntryRequiredPiNpadPresentButPinWasNotEntered = tvr3[3],
                            PinEntryRequiredAndPiNpadNotPresentOrNotWorking = tvr3[4],
                            PinTryLimitExceeded = tvr3[5],
                            UnrecognisedCvm = tvr3[6],
                            CardholderVerificationWasNotSuccessful = tvr3[7],
                            MerchantForcedTransactionOnline = tvr4[3],
                            TransactionSelectedRandomlyForOnlineProcessing = tvr4[4],
                            UpperConsecutiveOfflineLimitExceeded = tvr4[5],
                            LowerConsecutiveOfflineLimitExceeded = tvr4[6],
                            TransactionExceedsFloorLimit = tvr4[7],
                            ScriptProcessingFailedAfterFinalGenerateAc = tvr5[4],
                            ScriptProcessingFailedBeforeFinalGenerateAc = tvr5[5],
                            IssuerAuthenticationFailed = tvr5[6],
                            DefaultTdolUsed = tvr5[7],
                            OrgTvr = TvrOrg
                        };
                    }
                }
                return null;
            }
            private set { }
        }

        [IccTag(Tag = "9A", MinLength = 3, MaxLength = 3, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TransactionDate
        {
            get
            {
                return getTagValue(IccTag.TransactionDate);
            }
            private set { }
        }

        [IccTag(Tag = "9C", MinLength = 1, MaxLength = 1, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TransactionType
        {
            get
            {
                return getTagValue(IccTag.TransactionType);
            }
            private set { }
        }

        [IccTag(Tag = "C0", MinLength = 8, MaxLength = 8, TagSupport = IccTagMasterVisaSupport.Visa, NetworkStream = IccNetworkStream.Request)]
        public string SecondaryPinBlock
        {
            get
            {
                return getTagValue(IccTag.SecondaryPinBlock);
            }
            private set { }
        }

        [IccTag(Tag = "5F2A", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TransactionCurrencyCode
        {
            get
            {
                return getTagValue(IccTag.TransactionCurrencyCode);
            }
            private set { }
        }

        [IccTag(Tag = "5F34", MinLength = 1, MaxLength = 1, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string PanSequnceNumber
        {
            get
            {
                return getTagValue(IccTag.PanSequnceNumber);
            }
            private set { }
        }

        [IccTag(Tag = "9F02", MinLength = 6, MaxLength = 6, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TransactionAmountOrAmountAuthorized
        {
            get
            {
                return getTagValue(IccTag.TransactionAmountOrAmountAuthorized);
            }
            private set { }
        }

        [IccTag(Tag = "9F03", MinLength = 6, MaxLength = 6, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string AmountOther
        {
            get
            {
                return getTagValue(IccTag.AmountOther);
            }
            private set { }
        }

        [IccTag(Tag = "9F06", MinLength = 5, MaxLength = 16, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string ApplicationIdentifierTerminal
        {
            get
            {
                return getTagValue(IccTag.ApplicationIdentifierTerminal);
            }
            private set { }
        }

        [IccTag(Tag = "9F09", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Request)]
        public string TerminalApplicationVersionNumber
        {
            get
            {
                return getTagValue(IccTag.TerminalApplicationVersionNumber);
            }
            private set { }
        }

        /// <summary>
        /// Length is variable by Visa or Master
        /// Master: 8-22
        /// Visa: 1-32
        /// </summary>
        [IccTag(Tag = "9F10", MinLength = 1, MaxLength = 32, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string IssuerApplicationData
        {
            get
            {
                return getTagValue(IccTag.IssuerApplicationData);
            }
            private set { }
        }

        [IccTag(Tag = "9F1A", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TerminalCountryCode
        {
            get
            {
                return getTagValue(IccTag.TerminalCountryCode);
            }
            private set { }
        }

        [IccTag(Tag = "9F1E", MinLength = 8, MaxLength = 8, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string InterfaceDeviceSerialNumber
        {
            get
            {
                return getTagValue(IccTag.InterfaceDeviceSerialNumber);
            }
            private set { }
        }

        /// <summary>
        /// ICC ARQC / TC DATA
        /// </summary>
        [IccTag(Tag = "9F26", MinLength = 8, MaxLength = 8, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string ApplicationCryptogram
        {
            get
            {
                return getTagValue(IccTag.ApplicationCryptogram);
            }
            private set { }
        }

        [IccTag(Tag = "9F27", MinLength = 1, MaxLength = 1, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Request)]
        public string CryptogramInformationData
        {
            get
            {
                return getTagValue(IccTag.CryptogramInformationData);
            }
            private set { }
        }

        [IccTag(Tag = "9F33", MinLength = 3, MaxLength = 3, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public TerminalCapability TerminalCapabilities
        {
            get
            {
                if (_tlvParser.ObjectList.Any(t => t.TagStr == IccTag.TerminalCapabilities))
                {
                    TlvObject tlvObject = _tlvParser.ObjectList.FirstOrDefault(t => t.TagStr == IccTag.TerminalCapabilities);

                    if (tlvObject != null)
                    {
                        byte[] terminalCapability = tlvObject.Value;
                        TerminalCapabilitiesOrg = MessageParserHelper.ByteArrayToHexString(terminalCapability, false);
                        bool[] tc1 = Convert.ToString(terminalCapability[0], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tc2 = Convert.ToString(terminalCapability[1], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();
                        bool[] tc3 = Convert.ToString(terminalCapability[2], 2).PadLeft(8, '0').ToCharArray().Select(chr => chr == '1').ToArray();

                        TerminalCapabilities = new TerminalCapability
                        {
                            IcWithContacts = tc1[5],
                            MagneticStripe = tc1[6],
                            ManualKeyEntry = tc1[7],
                            NoCvmRequired = tc2[3],
                            EncipheredPiNforOfflineVerification = tc2[4],
                            SignaturePaper = tc2[5],
                            EncipheredPiNforOnlineVerification = tc2[6],
                            PlaintextPiNforIccVerification = tc2[7],
                            CardCapture = tc3[5],
                            OrgTerminalCapabilities = TerminalCapabilitiesOrg
                        };
                    }
                }
                return null;
            }
            private set { }
        }

        /// <summary>
        /// ICC CVR
        /// </summary>
        [IccTag(Tag = "9F34", MinLength = 3, MaxLength = 3, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Request)]
        public Cvm CvmResult
        {
            get
            {
                if (_tlvParser.ObjectList.Any(t => t.TagStr == IccTag.CvmResult))
                {
                    TlvObject tlvObject = _tlvParser.ObjectList.FirstOrDefault(t => t.TagStr == IccTag.CvmResult);
                    if (tlvObject != null)
                    {
                        byte[] cvmData = tlvObject.Value;

                        if (cvmData.Length > 0)
                        {
                            CvmOrg = MessageParserHelper.ByteArrayToHexString(cvmData, false);

                            Cvm cvm = new Cvm();

                            string cvm1 = Convert.ToString(cvmData[0], 2).PadLeft(8, '0');

                            if (cvm1.Substring(1, 1) == "0")
                            {
                                cvm.CvmSuccessful = false;
                            }
                            else
                            {
                                cvm.CvmSuccessful = true;

                                switch (cvm1.Substring(2, 6))
                                {
                                    case CvmRule.EncipheredPinVerificationPerformedByIcc:
                                        cvm.CvmRule = CvmRuleEnum.EncipheredPinVerificationPerformedByIcc;
                                        break;
                                    case CvmRule.EncipheredPinVerificationPerformedByIccAndSignature:
                                        cvm.CvmRule = CvmRuleEnum.EncipheredPinVerificationPerformedByIccAndSignature;
                                        break;
                                    case CvmRule.EncipheredPinVerifiedOnline:
                                        cvm.CvmRule = CvmRuleEnum.EncipheredPinVerifiedOnline;
                                        break;
                                    case CvmRule.FailCvmProcessing:
                                        cvm.CvmRule = CvmRuleEnum.FailCvmProcessing;
                                        break;
                                    case CvmRule.NoCvmRequired:
                                        cvm.CvmRule = CvmRuleEnum.NoCvmRequired;
                                        break;
                                    case CvmRule.PlaintextPinVerificationPerformedByIcc:
                                        cvm.CvmRule = CvmRuleEnum.PlaintextPinVerificationPerformedByIcc;
                                        break;
                                    case CvmRule.PlaintextPinVerificationPerformedByIccAndSignature:
                                        cvm.CvmRule = CvmRuleEnum.PlaintextPinVerificationPerformedByIccAndSignature;
                                        break;
                                    case CvmRule.SignaturePaper:
                                        cvm.CvmRule = CvmRuleEnum.SignaturePaper;
                                        break;
                                    case CvmRule.ThisValueIsNotAvailableForUse:
                                        cvm.CvmRule = CvmRuleEnum.ThisValueIsNotAvailableForUse;
                                        break;
                                    default:
                                        cvm.CvmRule = CvmRuleEnum.Other;
                                        break;
                                }
                            }
                            cvm.CvmCondition = (CvmCondition)cvmData[1];
                            cvm.CvmResult = (CvmResult)cvmData[2];
                        }
                    }
                }
                return null;
            }
            private set { }
        }

        [IccTag(Tag = "9F35", MinLength = 1, MaxLength = 1, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Request)]
        public TerminalType TerminalType
        {
            get
            {
                if (_tlvParser.ObjectList.Any(t => t.TagStr == IccTag.TerminalType))
                {
                    TlvObject tlvObject = _tlvParser.ObjectList.FirstOrDefault(t => t.TagStr == IccTag.TerminalType);
                    if (tlvObject != null)
                    {
                        TerminalTypeOrg = MessageParserHelper.ByteArrayToHexString(tlvObject.Value, false);
                        return TerminalType = new TerminalType
                        {
                            TerminalTypeValue = (TerminalTypeIcc)tlvObject.Value[0],
                            OrgTerminalType = TerminalTypeOrg
                        };
                    }
                }
                return null;
            }
            private set { }
        }

        /// <summary>
        /// ICC ATC
        /// </summary>
        [IccTag(Tag = "9F36", MinLength = 2, MaxLength = 2, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string ApplicationTransactionCounter
        {
            get
            {
                return getTagValue(IccTag.ApplicationTransactionCounter);
            }
            private set { }
        }

        [IccTag(Tag = "9F37", MinLength = 4, MaxLength = 4, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string UnpredictableNumber
        {
            get
            {
                return getTagValue(IccTag.UnpredictableNumber);
            }
            private set { }
        }

        [IccTag(Tag = "9F41", MinLength = 2, MaxLength = 4, TagSupport = IccTagMasterVisaSupport.Both, NetworkStream = IccNetworkStream.Request)]
        public string TransactionSequenceNumber
        {
            get
            {
                return getTagValue(IccTag.TransactionSequenceNumber);
            }
            private set { }
        }

        [IccTag(Tag = "9F53", MinLength = 1, MaxLength = 1, TagSupport = IccTagMasterVisaSupport.Master, NetworkStream = IccNetworkStream.Request)]
        public string TransactionCategoryCode
        {
            get
            {
                return getTagValue(IccTag.TransactionCategoryCode);
            }
            private set { }
        }

        [IccTag(Tag = "9F5B", MinLength = 1, MaxLength = 11, TagSupport = IccTagMasterVisaSupport.Visa, NetworkStream = IccNetworkStream.Request)]
        public string IssuerScriptResults
        {
            get
            {
                return getTagValue(IccTag.IssuerScriptResults);
            }
            private set { }
        }

        [IccTag(Tag = "9F6E", MinLength = 1, MaxLength = 5, TagSupport = IccTagMasterVisaSupport.Visa, NetworkStream = IccNetworkStream.Request)]
        public string FormFactorIndicator
        {
            get
            {
                return getTagValue(IccTag.FormFactorIndicator);
            }
            private set { }
        }

        [IccTag(Tag = "9F7C", MinLength = 1, MaxLength = 33, TagSupport = IccTagMasterVisaSupport.Visa, NetworkStream = IccNetworkStream.Request)]
        public string CustomerExclusiveData
        {
            get
            {
                return getTagValue(IccTag.CustomerExclusiveData);
            }
            private set { }
        }

        public bool IsOffline { get; private set; }

        public string AppInterchangeProfileOrg { get; private set; }

        public string TerminalCapabilitiesOrg { get; private set; }

        public string IccData { get; private set; }

        public string TvrOrg { get; private set; }

        public string CvmOrg { get; private set; }

        public string TerminalTypeOrg { get; private set; }

        public void AddTag(string tag, string value)
        {
            TlvObject tlvTag82Object = new TlvObject(tag, MessageParserHelper.HexStr2ByteArray(value));
            _tlvParser.AddTlvObject(tlvTag82Object);

            IccData = string.Empty;
            foreach (var item in _tlvParser.ObjectList)
            {
                IccData += string.Format("{0}{1}{2}", item.TagStr, item.LengthStr, item.ValueStr);

            }
        }

        public void RemoveTag(string tag)
        {
            var tagObject = _tlvParser.ObjectList.FirstOrDefault(r => r.TagStr == tag);

            if (tagObject != null)
                _tlvParser.ObjectList.Remove(tagObject);

            IccData = string.Empty;
            foreach (var item in _tlvParser.ObjectList)
            {
                IccData += string.Format("{0}{1}{2}", item.TagStr, item.LengthStr, item.ValueStr);
            }
        }

        private string getTagValue(string tag)
        {
            var tagObject = _tlvParser.ObjectList.FirstOrDefault(r => r.TagStr == tag);

            if (tagObject != null)
                return tagObject.ValueStr;
            return string.Empty;
        }

        public override string ToString()
        {
            return IccData;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class IccTagAttribute : Attribute, IDisposable
    {
        public string Tag { get; set; }
        public ushort MinLength { get; set; }
        public ushort MaxLength { get; set; }
        public IccTagMasterVisaSupport TagSupport { get; set; }

        public IccNetworkStream NetworkStream { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public enum IccTagMasterVisaSupport
    {
        Master = 1,
        Visa = 0,
        Both = 2
    }

    public enum IccNetworkStream
    {
        Request = 0,
        Response = 1
    }
}