using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[CARD_PIN_STATUS]")]
    public class CARD_PIN_STATUS
    {
        [Key]
        public int CARD_PIN_STATUS_ID { get; set; }
        public long? CARD_ID { get; set; }
        public int? PIN_TRY_COUNT { get; set; }
        public DateTime WRONG_PIN_DATE { get; set; }
    }
}