namespace Verisoft.CardixNET.TMS.Common
{

    public static class Constant
    {
        public static readonly string Flag = "FLAG";
        public static readonly string ObjectType = "OBJECT_TYPE";
        public static readonly string ContactInfoType = "CONTACTINFO_TYPE";
        public static readonly string PaymentDelayType = "PAYMENT_DELAY_TYPE";
        public static readonly string Brand = "BRAND";
        public static readonly string BrandShare = "BRAND_SHARE";
        public static readonly string ProductType = "PRODUCT_TYPE";
        public static readonly string UserType = "USER_TYPE";
        public static readonly string TerminalModel = "TERMINAL_MODEL";
        public static readonly string SharedBrand = "SHARED_BRAND";
        public static readonly string TerminalAcquirerStatus = "TERMINALACQUIRER_STATUS";
        public static readonly string ContactStatisticsStatus = "CONTACT_STATISTICS_STATUS";
        public static readonly string CertificateType = "CER_TYPE";
    }

    public static class ParameterTableTypes
    {
        public static class VTERM
        {
            public static readonly string Name = "VTERM";
            public static readonly string Value = "0001";
            public static readonly string Version = "00000001";
        }

        public static class VBIN
        {
            public static readonly string Name = "VBIN";
            public static readonly string Value = "0002";
            public static readonly string Version = "00000001";
        }

        public static class VEOD
        {
            public static readonly string Name = "VEOD";
            public static readonly string Value = "0003";
            public static readonly string Version = "00000001";
        }

        public static class VCOM
        {
            public static readonly string Name = "VCOM";
            public static readonly string Value = "0004";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCON
        {
            public static readonly string Name = "VEMVCON";
            public static readonly string Value = "0005";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCLSPP3
        {
            public static readonly string Name = "VEMVCLSPP3";
            public static readonly string Value = "0006";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCLSPP2
        {
            public static readonly string Name = "VEMVCLSPP2";
            public static readonly string Value = "0007";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCLSPW2
        {
            public static readonly string Name = "VEMVCLSPW2";
            public static readonly string Value = "0008";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCAK
        {
            public static readonly string Name = "VEMVCAK";
            public static readonly string Value = "0009";
            public static readonly string Version = "00000001";
        }

        public static class VCERTROOT
        {
            public static readonly string Name = "VCERTROOT";
            public static readonly string Value = "0012";
            public static readonly string Version = "00000001";
        }
        public static class VCERTCLIENT
        {
            public static readonly string Name = "VCERTCLIENT";
            public static readonly string Value = "0013";
            public static readonly string Version = "00000001";
        }
        public static class VCERTKEY
        {
            public static readonly string Name = "VCERTKEY";
            public static readonly string Value = "0014";
            public static readonly string Version = "00000001";
        }

        public static class VAPPLICATION
        {
            public static readonly string Name = "VAPPLICATION";
            public static readonly string Value = "0015";
            public static readonly string Version = "00000001";
        }

        public static class ConnectionType
        {
            public static readonly string Manual = "00";
            public static readonly string WF = "01";
            public static readonly string BT = "02";
            public static readonly string VRS = "03";
        }
    }
}