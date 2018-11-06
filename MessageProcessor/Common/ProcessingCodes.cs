namespace Verisoft.CardixNET.TMS.Common
{
    public static class ProcessingCodes
    {
        public const string Sale                           = "009800";
        public const string SaleReceiptCopy                = "009899";
        public const string Void                           = "029800";
        public const string VoidReceiptCopy                = "029899";
        public const string OriginalVoid                   = "229800";
        public const string OriginalVoidReceiptCopy        = "229899";
        public const string Refund                         = "209800";
        public const string RefundReceiptCopy              = "209899";
        public const string PrmDownload                    = "900000";
        public const string PrmDownloadContinue            = "900001";
        public const string PrmCertDownload                = "900005";
        public const string PrmCertDownloadContinue        = "900006";
        public const string PrmCertComplete                = "900008";
        public const string PrmDownloadComplete            = "900009";
        public const string Summary                        = "929800";
        public const string EndOfDay                       = "949800";
        public const string EndOfDayReceiptCopy            = "949899";
        public const string PrmRemoteDownload              = "900003";
        public const string PrmRemoteDownloadContinue      = "900004";
    }
}