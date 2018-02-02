namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public enum OperationsCode
    {
        PP_ACTIVATION = 1,
        PP_CARD_LOAD = 2,
        PP_PRE_AUTHORIZATION = 3,
        PP_PRE_AUTHORIZATION_COMPLETION = 4,
        PP_PURCHASE = 5,
        PP_INQUIRY = 6,
        PP_CASH_WITHDRAWAL = 7,
        PP_PAYMENT = 8,
        PP_RETURN = 9,
        PP_PIN_CHANGE = 10,
        PP_REVERSAL = 11,
        PP_QUASI_CASH = 35,
        PP_INQUIRYWITHPIN = 38,
        PP_PRE_AUTHORIZATION_ADVICE = 39,
        TRANSFER = 40,
        BATCH_SETTLEMENT = 43,
        BATCH_UPLOAD = 44
    }

    public enum PropertyType
    {
        /// <summary>
        /// Left-justified with trailing spaces
        /// </summary>
        AN = 0,

        /// <summary>
        /// Left-justified with trailing spaces
        /// </summary>
        ANS = 1,

        /// <summary>
        /// Left-justified with trailing spaces
        /// </summary> 
        NS = 2,

        /// <summary>
        /// BCD
        /// </summary>
        NP = 3,

        /// <summary>
        /// Variable data length can be 1-99
        /// </summary>
        LLV = 4,

        /// <summary>
        /// Variable data length can be 1-999 or 1-255
        /// </summary>
        LLLV = 5,

        /// <summary>
        /// ‘C’ indicates a positive amount (credit).
        /// ‘D’ indicates a negative amount (debit).
        /// For zero amounts, ‘0’ may be used.
        /// </summary>
        X = 6,

        BitMap = 7,

        Byte = 8,

        /// <summary>
        /// Variable data length can be 1-999 or 1-255  - Field Length 2 BYTE
        /// </summary>
        LLLV2 = 9

    }

    public enum PropertyCondition
    {
        //Unspecified = 0,
        Conditional = 0,
        Mandatory = 1,
        Optional = 3
    }

    public enum FieldFormat
    {
        Alpha = 0,
        Numeric,
        Special,
        AlphaNumeric,
        AlphaSpecial,
        NumericSpecial,
        AlphaNumericSpecial,
        Binary,
        BitMap,
        Track,
        Byte
    }

    public enum IsoVersion : byte
    {
        V1987 = 0,
        V1993,
        V2003,
        Private = 9
    }

    public enum IsoClass : byte
    {
        Authorization = 1,
        Financial,
        File,
        Reversal,
        Reconciliation,
        Administrative,
        Fee,
        Network,
        Reserved
    }

    public enum IsoFunction : byte
    {
        Request = 0,
        RequestResponse,
        Advice,
        AdviceResponse,
        Notification,
        Ack = 8,
        Nak
    }

    public enum IsoOrigin : byte
    {
        Acquirer = 0,
        AcquirerRepeat,
        Issuer,
        IssuerRepeat,
        Other,
        OtherRepeat
    }

    public enum FieldStringFormat
    {
        Null = 0,
        MMDD,
        YYMM,

        /// <summary>
        /// Positions 1-23 Address
        /// Positions 24-36 City
        /// Positions 37-38 State (alpha representation)
        /// Positions 39-40 Country
        /// </summary>
        MerchantLocation,

        /// <summary>
        /// 
        /// </summary>
        PosConditionCode,


        NationalPointOfService,


        StarId,//?


        AdviceReversalCode,
        OriginalDataElement,
        TransactionDescription,
        ICC,//?
        FraudData,
        IssuerIdentificationCode,
        hhmmss,
        AcquirerInstitutionIdentificationCode,
        Field123,
        /// <summary>
        /// MMDDhhmmss
        /// </summary>
        TransactionDateTime,

        /// <summary>
        /// a:Decimal number of digit
        /// B:Actual number
        /// </summary>
        aBBBBBBB
    }

    public enum CardMessageType
    {
        /// <summary>
        /// Pan, Expire Date must be present
        /// </summary>
        Manual = 0,

        /// <summary>
        /// Track2 and Pin must be present
        /// </summary>
        MagneticStripe,

        /// <summary>
        /// Track 2 must be present
        /// </summary>
        MagneticStripePinNotPresent,

        /// <summary>
        /// ICC and Pin must be present
        /// </summary>
        ContactEmv,

        /// <summary>
        /// ICC must be present
        /// </summary>
        ContactEmvPinNotPresent,

        /// <summary>
        /// ICC and Pin must be present
        /// </summary>
        ContactlessEmv,

        /// <summary>
        /// ICC must be present
        /// </summary>
        ContactlessEmvPinNotPresent,

        /// <summary>
        /// Pan, ExpireDate and CVI2 must be present
        /// </summary>
        Ecommerce,

        /// <summary>
        /// Online pin change yapıldıktan sonra Field 55 unblock ya da offline pin change script gönderilecek.
        /// </summary>
        PinChange = 9,

        /// <summary>
        /// Response to Error
        /// </summary>
        Unkonwn = 10
    }


    public enum EnigmaKeyTypes
    {
        MK_AC = 2,
        MK_MAC_SMI = 3,
        MK_ENC_SMC = 4,
        CVKA_B = 5,
        PVK = 6
    }

    public enum EnigmaDefaultKeyTypes
    {
        DEDK = 1,
        PEK_IWK = 7,
        KEK = 8
    }

    public enum CardStatus
    {
        READY_FOR_VERISOFT = 52,
        PRE_PERSONALIZED = 53,
        PERSONALIZED = 54,
        DELIVERED = 55,
        ACTIVE = 56,
        EXPIRED = 57,
        CANCELLED = 59,
        TRANSFERRED = 60,
        LOST_STOLEN = 154,
        BLOCKED = 339,
        TO_BE_PRINTED = 489,
        SENT_TO_PERSONALIZATION = 490,
        WAINTING_FOR_OUT_FILE = 496,
        READY_TO_TRANSFER = 862,
        TEMP_BLOCKED = 936
    }

    public enum ActivationMethod
    {
        SMS = 51,
        PHONE = 53,
        FAX = 55,
        E_MAIL = 57,
        POS = 59,
        CALL_CENTER = 61
    }

    public enum CARDTYPEPREPAID
    {
        PASSIVE = 552,
        ACTIVE = 553
    }

    public enum CARDTYPESTATUS
    {
        PASSIVE = 548,
        ACTIVE = 545
    }

    public enum LifeCycleIndicator
    {
        Day = 1,
        Hours = 2,
        Minutes = 3
    }

    public enum CARDTYPEBONUS
    {
        ACTIVE = 550,
        PASSIVE = 551
    }

    public enum COLLECTBONUSACTIVE
    {
        ACTIVE = 632,
        PASSIVE = 633
    }

    public enum REDEEMBONUSACTIVE
    {
        ACTIVE = 634,
        PASSIVE = 635
    }

    public enum USEPREPAIDACTIVE
    {
        YES = 636,
        NO = 637
    }

    public enum LOADPREPAIDACTIVE
    {
        YES = 639,
        NO = 638
    }

    public enum REFUND
    {
        YES = 784,
        NO = 785
    }

    public enum RECONCILIATIONSTATUS
    {
        FINISHED = 888,
        FINISHED_BY_DIFFERENCES = 891
    }

    public enum YES_NO
    {
        YES = 784,
        NO = 785
    }

    public enum BONUSRATETYPE
    {
        PERCENT = 788,
        FLAT = 789,
        NONE = 923
    }

    public enum TRANSFERTIMING
    {
        NOW = 814,
        AUTO = 815,
        LATER_MANUAL = 816
    }

    public enum TRANSFER_STATUS
    {
        WAITING_FOR_TRANSFER = 862,
        COMPLETED = 863,
        CANCELLED = 864
    }
}