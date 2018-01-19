namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public static class ProcessingCode
    {
        public const string PURCHASE = "000000";
        public const string RETURN = "200000";
        public const string REVERSAL = "220000";
        public const string CARDLOAD = "700000";
        public const string CARDACTIVATION = "720000";
        public const string MINISTATEMENTENQUIRY = "910000";
        public const string BALANCEENQUIRY = "310000";
        public const string BONUSBALANCEENQUIRY = "450000";
        public const string TRANSFER = "400000";
        public const string ENDOFDAY = "500000";
        public const string BATCH_SETTLEMENT = "920000";
    }
    public static class OperationCodeAccountType
    {
        public const string DefaultAccount = "00";
        public const string SavingsAccount = "10";
        public const string CheckingAccount = "20";
        public const string CreditCardAccount = "30";
        public const string CreditLineAccount = "38";
        public const string UniversalAccount = "40";
        public const string MoneyMarketInvestmentAccount = "50";
        public const string IraInvestmentAccount = "58";
        public const string RevolvingLoanAccount = "90";
        public const string InstallmentLoanAccount = "91";
        public const string RealEstateLoanAccount = "92";
    }
    public static class PosServiceEntryMode
    {
        public const string Unspecified = "00";
        public const string Manual = "01";
        public const string MagneticStripe = "02";
        public const string Barcode = "03";
        public const string Ocr = "04";
        public const string EmvChipTransaction = "05";
        public const string ManualKeyEntered = "06";
        public const string EmvContactlessChipTransaction = "99";
        public const string PanEntryViaElectronicCommerce = "09";
        public const string FallBack = "80";
        public const string PanManuallyEntryViaElectronicCommerce = "81";
        public const string FullMagneticStripe = "90";
        public const string ContactlessChipTransaction = "91";
    }
    public static class AmountType
    {
        public const string Unspecified = "00";

        public const string AccountLedgerBalance = "01";

        public const string AccountAvailableBalance = "02";

        public const string CreditLine = "16";

        /// <summary>
        /// Available Balance + Overdraft)
        /// </summary>
        public const string AccessibleBalance = "17";

        /// <summary>
        /// May be received by Acquirers in response to credit balance inquiries.
        /// </summary>
        public const string AmountRemainingThisCycle = "20";

        /// <summary>
        /// May be present in healthcare transactions
        /// </summary>
        public const string CoPayment = "3S";

        /// <summary>
        /// Required if cash is given with transaction 
        /// </summary>
        public const string AmountofCashorNegotiableItemsGiventotheCustomer = "40";

        /// <summary>
        /// Used for Healthcare POS Purchase transactions to convey the Total Qualified Healthcare amount
        /// </summary>
        public const string TotalQualifiedHealthcareAmount = "4S";

        public const string HealthcareTransitAmount = "4T";

        public const string PrescriptionOrRxAmount = "4U";

        /// <summary>
        /// May be present in healthcare transactions.
        /// </summary>
        public const string VisionAmount = "4V";

        /// <summary>
        /// May be present in healthcare transactions.
        /// </summary>
        public const string ClinicOrMedicalAmount = "4W";

        /// <summary>
        /// May be present in healthcare transactions.
        /// </summary>
        public const string DentalAmount = "4X";

        /// <summary>
        /// Used for POS pre-authorization, purchase and prepaid card load transactions to convey the authorized amount
        /// </summary>
        public const string AuthorizedAmount = "58";

        public const string CheckAmountVerifiedCheckDeposit = "92";

        /// <summary>
        /// Used to support verified cash deposit transactions
        /// </summary>
        public const string CashAmount = "93";

        /// <summary>
        /// Used to support unverified cash deposit transactions.
        /// </summary>
        public const string CashAmountUnverifiedCashDepositorCash = "94";

        /// <summary>
        /// Used to support unverified check deposit transactions
        /// </summary>
        public const string CheckAmountUnverifiedCheckDeposit = "95";
    }

    #region 058 params

    /// <summary>
    /// Position 1
    /// </summary>
    public enum TerminalOperation
    {
        Attented = 0,
        Unattented = 1
    }

    /// <summary>
    /// Position 2
    /// </summary>
    public enum CustomerOperation
    {
        CustomerOperated = 0,
        MerchantOperated = 1,
        Administrative = 2
    }

    /// <summary>
    /// Position 3
    /// </summary>
    public enum OnOffPremise
    {
        OnPremise = 0,
        OffPremise = 1
    }

    /// <summary>
    /// Position 4
    /// </summary>
    public enum CardholderPresence
    {
        CustomerPresent = 0,
        CustomerNotPresent = 1,
        CustomerNotPresentMailOrder = 2,
        CustomerNotPresentTelephoneOrder = 3,
        CustomerNotPresentStandingOrder = 4,
        PreAuthorizePurchase = 8,
        DeferredBilling = 9
    }

    /// <summary>
    /// Position 5
    /// </summary>
    public enum CardPresence
    {
        CardPresent = 0,
        CardNotPresent = 1,
        PreAuthorizePurchase = 8
    }

    /// <summary>
    /// Position 6
    /// </summary>
    public enum DeviceCardRetention
    {
        PosDoesntHasCardRetentionCapabilities = 0,
        PosHasCardRetentionCapabilities = 1
    }

    /// <summary>
    /// Position 7
    /// </summary>
    public enum TransactionDisposition
    {
        OriginalPresentment = 0,
        PreviouslyAuthorizedRequestStandin = 4,
        ResubmitStandin = 5,
        CardValidationCheck = 8
    }

    //Position 8
    public enum SecurityCondition
    {
        NoSecurityConcern = 0,
        SuspectedFraud = 1,
        IdentitificationVerified = 2,
        ElectronicCommerceTransactionWithDigitalSignature = 3,
        ElectronicCommerceTransactionSecurityUnknown = 4,
        ElectronicTransactionSecureWithCardholderCertificate = 5,
        ElectronicTransactionSecureWithoutCardholderCertificate = 6,
        ElectronicCommerceTransactionChannelEncrypted = 7,
        CvcCvc2Cvc3CvvCvv2Cvv3VerificationSuccessfulVerification = 8,
        CvcCvc2Cvc3CvvCvv2Cvv3VerificationUnsuccessfulVerification = 9
    }

    /// <summary>
    /// Position 9-10
    /// </summary>
    public static class TerminalType
    {
        public const string AdministrativeTerminal = "00";
        public const string PosTerminal = "01";
        public const string AtmTerminal = "02";
        public const string HomeTerminal = "03";
        public const string Ecr = "04";
        public const string CallCenterOperator = "05";
        public const string TravelersCheckMachine = "06";
        public const string FuelMachine = "07";
        public const string PosScripMachine = "08";
        public const string CouponMachine = "09";
        public const string TicketMachine = "10";
        public const string Teller = "12";
        public const string FrancihseTeller = "13";
        public const string PersonalBanking = "14";
        public const string PublicUtility = "15";
        public const string Vending = "16";
        public const string SelfService = "17";
        public const string Authorization = "18";
        public const string Payment = "19";
        public const string VruUnit = "20";
        public const string MobileDevice = "21";
        public const string ScreenPhone = "24";
        public const string InternetTerminal = "25";
        public const string MicrTerminal = "26";
    }

    /// <summary>
    /// Position 11
    /// </summary>
    public enum TerminalInputCapability
    {
        Unknown = 0,
        TerminalIsNotUsed = 1,
        MagneticStripeReadCapability = 2,
        BarcodeReadCapability = 3,
        OcrReadCapability = 4,
        IntegratedChipCardReadCapability = 5,
        RfidCapability = 6,
        TerminalDoesNotReadCardData = 9
    }


    #endregion

    public static class NetworkMessageNII
    {
        public const string HandshakeEchoTest = "361";
    }

    public static class MTI
    {
        public const string AuthorizationRequest = "0100";
        public const string RequestResponse = "0110";
        public const string AuthorizationAdvice = "0120";
        public const string AuthorisationAdviceRepeat = "0121";
        public const string IssuerResponsetoAuthorizationAdvice = "0130";
        public const string AcquirerFinancialRequest = "0200";
        public const string IssuerResponsetoFinancialRequest = "0210";
        public const string AcquirerFinancialAdvice = "0220";
        public const string AcquirerFinancialAdviceRepeat = "0221";
        public const string IssuerResponsetoFinancialAdvice = "0230";
        public const string BatchUpload = "0320";
        public const string BatchUploadResponse = "0330";
        public const string AcquirerReversalRequest = "0400";
        public const string AcquirerReversalRequest420 = "0420";
        public const string BatchSettlementResponse = "0510";
        public const string NetworkManagementRequest = "0800";
        public const string NetworkManagementResponse = "0810";
        public const string NetworkManagementAdvice = "0820";
    }

    public static class AuthorizationParam
    {
        public const string PINBAYPASS = "PINBAYPASS";
        public const string LIMITCONTROL = "LIMITCONTROL";
        public const string PREAUTHCOMPOVERDRAFTPERCENT = "PREAUTHCOMPOVERDRAFTPERCENT";
    }

    public static class IccTag
    {
        public const string IssuerScriptTemplate1 = "71";
        public const string IssuerScriptTemplate2 = "72";
        public const string AuthorisatioCode = "8A";
        public const string ApplicationInterchangeProfile = "82";
        public const string DedicatedFileName = "84";
        public const string IssuerAuthenticationData = "91";
        public const string TerminalVerificationResult = "95";
        public const string TransactionDate = "9A";
        public const string TransactionType = "9C";
        public const string SecondaryPinBlock = "C0";
        public const string TransactionCurrencyCode = "5F2A";
        public const string PanSequnceNumber = "5F34";
        public const string TransactionAmountOrAmountAuthorized = "9F02";
        public const string AmountOther = "9F03";
        public const string ApplicationIdentifierTerminal = "9F06";
        public const string TerminalApplicationVersionNumber = "9F09";
        public const string IssuerApplicationData = "9F10";
        public const string IssuerScriptIdentifier = "9F18";
        public const string TerminalCountryCode = "9F1A";
        public const string InterfaceDeviceSerialNumber = "9F1E";
        public const string ApplicationCryptogram = "9F26";
        public const string CryptogramInformationData = "9F27";
        public const string TerminalCapabilities = "9F33";
        public const string CvmResult = "9F34";
        public const string TerminalType = "9F35";
        public const string ApplicationTransactionCounter = "9F36";
        public const string UnpredictableNumber = "9F37";
        public const string TransactionSequenceNumber = "9F41";
        public const string TransactionCategoryCode = "9F53";
        public const string IssuerScriptResults = "9F5B";
        public const string FormFactorIndicator = "9F6E";
        public const string CustomerExclusiveData = "9F7C";
        
    }

    public static class MerchantPartialAmountApprovalCapability
    {
        public const string NotSupported = "0";
        public const string Supported = "1";
        public const string Supported2 = "2";
    }

    public static class LtvTags
    {
        public const string CARD_PIN = "A0";
        public const string RECEIPT_SLOGAN = "A1";
        public const string ACTIVATION_DATE = "A10";
        public const string RECEIPT_MESSAGE = "A2";
        public const string DISPLAY_MESSAGE = "A3";
        public const string RECEIPT_CAMPAIN_MSG = "A4";
        public const string GSM_NUMBER = "A5";
        public const string BIRTHDATE = "A6";
        public const string MINIEXTRE_MSG1 = "A7";
        public const string MINIEXTRE_MSG2 = "A8";
        public const string MINIEXTRE_MSG3 = "A9";
        public const string CARD_CUSTOMER = "B0";
        public const string MINIEXTRE_MSG4 = "B1";
        public const string MINIEXTRE_MSG5 = "B2";
        public const string CARD_SERIAL = "B3";
        public const string INVOICE_NO = "B4";
        public const string MIFARE_SERIALNO = "B5";
        public const string LANGUAGE = "B6";
        public const string CARD_TYPE = "B7";
        public const string TXPERMISSION = "N1";
        public const string BATCHNO = "N2";
        public const string RECONCILIATIONSUM = "N3";
        public const string CARD_SERIAL_NUMBER = "N4";
        public const string REWARD_BONUS = "Y1";
        public const string REDEEM_BONUS = "Y2";
        public const string TOTAL_BONUS = "Y3";
        public const string PREPAID_BALANCE = "Y4";
    }
}