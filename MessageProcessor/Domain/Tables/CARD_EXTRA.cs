using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[CARD_EXTRA]")]
    public class CARD_EXTRA
    {
        [Key]
        public long CARD_EXTRA_ID { get; set; }
        public long CARD_ID { get; set; }
        public string APPLICATION { get; set; }
        public string ATC { get; set; }
    }
}