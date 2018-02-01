using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities
{
    [Table("CARDIX.RESPONSE_CODES")]
    public class RESPONSE_CODES
    {
        [Key]
        public int RESPONSE_CODE_ID { get; set; }

        public string RESPONSE_CODE { get; set; }

        public string INTERNAL_RESPONSE_CODE { get; set; }

        public string INTERNAL_ERROR_MESSAGE { get; set; }
    }
}