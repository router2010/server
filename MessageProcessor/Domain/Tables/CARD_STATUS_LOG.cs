using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("LOGS.[CARD_STATUS_LOG]")]
    public class CARD_STATUS_LOG
    {
        [Key]
        public int CARD_STATUS_LOG_ID { get; set; }
        public long CARD_ID { get; set; }
        public string SOURCE { get; set; }
        public int OLD_STATUS { get; set; }
        public int NEW_STATUS { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int? INSERTUSER_ID { get; set; }
    }
}