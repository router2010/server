namespace Verisoft.CardixNET.TMS.Common.Email.Model
{
    public class EODDetailModel
    {
        public string CardTypeName { get; set; }

        public int SaleCount { get; set; }
        public string SaleAmount { get; set; }
        public string TIPAmount { get; set; }
        public int VoidCount { get; set; }
        public string VoidAmount { get; set; }

        public int RefundCount { get; set; }
        public string RefundAmount { get; set; }

        public int TotalCount { get; set; }
    }
}