namespace Verisoft.CardixNET.TMS.Common
{
    public static class Enums
    {
        public enum Flag
        {
            ACTIVE = 1,
            SETUP = 3096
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

        public enum DeviceType
        {
            Android = 3094,
            Iphone = 3095,
            Flypos = 3111
        }
        public enum CertificateVersion
        {
            NewVersion = 1,
            OldVersion = 0
        }
        public enum TableType
        {
            VTERM = 2045,
            VEOD = 2055,
            VCOM = 2056,
            VBIN = 2057,
            VEMVCON = 2058,
            VEMVCLSPP3 = 2059, //Master
            VEMVCLSPW2 = 2060,  //Visa
            VEMVCAK = 3066,
            VCERTROOT = 3108,
            VCERTCLIENT = 3109,
            VCERTKEY = 3110,
            VAPPLICATION = 3112
        }

        public enum ObjectType
        {
            Merchant = 3,
            Terminal = 4,
            BIN = 1033,
            TerminalAcquirer = 2040,
            Chain = 3093
        }

        public enum TerminalAcquirerStatus
        {
            Active = 2041,
            Passive = 2043
        }
    }
}