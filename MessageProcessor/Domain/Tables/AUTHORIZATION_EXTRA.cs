using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("TRANSACTIONS.[AUTHORIZATION_EXTRA]")]
    public class AUTHORIZATION_EXTRA
    {
        [Key]
        public long AUTHORIZATION_EXTRA_ID { get; set; }
        public short AUTHORIZATION_TYPE { get; set; }
        public long AUTHORIZATION_ID { get; set; }
        public long? MAIN_AUTHORIZATION_ID { get; set; }
        public long CARD_ID { get; set; }
        public string CARDNO_HASH { get; set; }
        public string RET_REFNO { get; set; }
        public decimal? REQUESTED_AMOUNT { get; set; }
        public DateTime? COMPLETED_DATE { get; set; }
        public DateTime? RELEASED_DATE { get; set; }
        public long? REVERSAL_SOURCE { get; set; }
        public bool COMPLETEDBY_REVERSAL { get; set; }
        public bool COMPLETED { get; set; }
    }
}