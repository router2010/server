namespace Verisoft.CardixNET.TMS.Domain.ResponseData.VTERM.Model
{
    public class VTerm
    {
        public string AcquirerId { get; set; }
        public int AcquirerNameLen { get; set; }
        public string AcquirerName { get; set; }
        public string AcquirerTermId { get; set; }
        public string AcquirerMerchantNo { get; set; }
        public byte BrandShare { get; set; }
        public int AcquirerShortNameLen { get; set; }
        public string AcquirerShortName { get; set; }
        public string ReceiptCode { get; set; }
        public int MerchantSlipNameLen { get; set; }
        public string MerchantSlipName { get; set; }
        public int MerchantSlipAddressLen { get; set; }
        public string MerchantSlipAddress { get; set; }
        public int MerchantCityLen { get; set; }
        public string MerchantCity { get; set; }
        public string MerchantPhone { get; set; }
        public string MCC { get; set; }
        public string TCC { get; set; }
        public string TerminalSupportPhone { get; set; }
        public string TerminalAutorisationPhone { get; set; }
        public string SSN { get; set; }
        public string TaxNumber { get; set; }
        public int TaxOfficeLen { get; set; }
        public string TaxOffice { get; set; }
        public int RFU { get; set; }
        public byte[] DoktorPosKdvOrani { get; set; }
        public byte[] DoktorPosStopajOrani { get; set; }
        public byte[] OfflineSurchargeOrani { get; set; }
        public string DefaultCurrency { get; set; }
        public byte Permission1 { get; set; }
        public byte Permission2 { get; set; }
        public byte Permission3 { get; set; }
        public byte Permission4 { get; set; }
        public byte Permission5 { get; set; }
        public byte Permission6 { get; set; }
        public byte Permission7 { get; set; }
        public byte Permission8 { get; set; }
        public byte Permission9 { get; set; }
        public byte Permission10 { get; set; }
        public int AcquirerIdTermIdExtendedDataLen { get; set; }
        public string AcquirerIdTermIdExtendedData { get; set; }
        public string PostCode { get; set; }
    }
}