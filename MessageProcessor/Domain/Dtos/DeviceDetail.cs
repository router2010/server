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
    }
}