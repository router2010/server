namespace Verisoft.CardixNET.TMS.Domain.Dtos
{
    public class DeviceDetail
    {
        public string SerialNo { get; set; }
        public string VersionNo { get; set; }
        public string BatchNo { get; set; }
        public string Stan { get; set; }
        public string RFU { get; set; }

        public override string ToString()
        {
            return string.Format("{0}{1}{2}{3}{4}", SerialNo, VersionNo, BatchNo, Stan, RFU);
        }

        //public string SerialNo { get; set; }
        //public string RFU { get; set; }
        //public string VendorCode { get; set; }
        //public string TermType { get; set; }
        //public string ApplicationVersion { get; set; }
        //public string OSVersion { get; set; }
        //public string DefaultAcquirerId { get; set; }
        //public string RFU_2 { get; set; }
        //public override string ToString()
        //{
        //    return string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", SerialNo, RFU, VendorCode, TermType, ApplicationVersion, OSVersion, DefaultAcquirerId, RFU_2);
        //}

    }

}