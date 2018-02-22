namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{

    public static class Enums
    {
        public enum Flag
        {
            ACTIVE = 1
        }

        public enum TableType
        {
            VTERM = 2045,
            VEOD = 2055,
            VCOM = 2056,
            VBIN = 2057,
            VEMVCON = 2058,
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

            Byte = 8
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
            AdviceReversalCode,
            OriginalDataElement,
            TransactionDescription,
            ICC, //?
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
    }
}