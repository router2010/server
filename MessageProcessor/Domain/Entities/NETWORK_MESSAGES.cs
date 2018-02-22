using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities
{
    [Table("LOG.[NETWORK_MESSAGES]")]
    public class NETWORK_MESSAGES
    {
        [Key]
        public int NETWORK_MESSAGES_ID { get; set; }

        public string MTI { get; set; }

        public string PROCESSING_CODE { get; set; }

        public string STAN { get; set; }

        public string RET_REFNO { get; set; }

        public string TERMINAL_SERIAL_NO { get; set; }

        public string TERMINAL_CODE { get; set; }

        public DateTime TXDATE { get; set; }

        public DateTime TX_HOST_DATE { get; set; }

        public DateTime TX_UTC_DATE { get; set; }

        public string ISO_MESSAGE { get; set; }

        public string RESPONSE_CODE { get; set; }

        public string INTERNAL_RESPONSE_CODE { get; set; }

        public string INTERNAL_ERROR_MESSAGE { get; set; }

        public string ERROR_MESSAGE { get; set; }
    }
}