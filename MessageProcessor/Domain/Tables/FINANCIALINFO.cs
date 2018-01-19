using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[FINANCIALINFO]")]
    public class FINANCIALINFO
    {
        [Key]
        public long CARD_ID { get; set; }
        public decimal NETBONUS { get; set; }
        public decimal TOTALAWARDBONUS { get; set; }
        public decimal TOTALREDEEMBONUS { get; set; }
        public decimal NETBALANCE { get; set; }
        public decimal TOTALLOADBALANCE { get; set; }
        public decimal TOTALREDEEMBALANCE { get; set; }
        public int TOTALCOUNT { get; set; }
        public DateTime? LASTTXDATE { get; set; }
    }
}