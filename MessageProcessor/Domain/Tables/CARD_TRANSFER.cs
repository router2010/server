using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[CARD_TRANSFER]")]
    public class CARD_TRANSFER
    {
        [Key]
        public int CARD_TRANSFER_ID { get; set; }
        public short ORGANIZATION_ID { get; set; }
        public short CARDPRODUCT_ID { get; set; }
        public int CARDOPTION { get; set; }
        public long CARDPOOL_ID { get; set; }
        public string OLD_CARDNO { get; set; }
        public string NEW_CARDNO { get; set; }
        public string DESCRIPTION { get; set; }
        public int BALANCE_TRANSFER { get; set; }
        public int BONUS_TRANSFER { get; set; }
        public int TRANSFER_TIMING { get; set; }
        public int TRANSFER_CASE { get; set; }
        public int TRANSFER_STATUS { get; set; }
        public DateTime? TRANSFERDATE { get; set; }
        public DateTime? SCHEDULEDATE { get; set; }
        public DateTime? CANCELLEDDATE { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
    }
}