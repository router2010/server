using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("LOGS.[NETWORK_MESSAGES]")]
    public class NETWORK_MESSAGES
    {
        [Key]
        public long NETWORK_MESSAGES_ID { get; set; }
        public string REQUEST_MTI { get; set; }
        public string RESPONSE_MTI { get; set; }
        public DateTime TXDATE { get; set; }
        public DateTime TX_HOST_DATE { get; set; }
        public DateTime TX_UTC_DATE { get; set; }
        public string STAN { get; set; }
        public string NETWORK_MANAGEMENT_INFORMATION_CODE { get; set; }
        public string MESSAGE_SECURITY_CODE { get; set; }
        public string ADDITIONAL_DATA { get; set; }
        public string REQUEST_ISO_MESSAGE { get; set; }
        public string RESPONSE_ISO_MESSAGE { get; set; }
        public string INTERNAL_RESPONSE_CODE { get; set; }
        public string INTERNAL_ERROR_MESSAGE { get; set; }
        public string RESPONSE_CODE { get; set; }
        public string ERROR_MESSAGE { get; set; }
    }
}