using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("TRANSACTIONS.[AUTHORIZATION_PARAM]")]
    public class AUTHORIZATION_PARAM
    {
        [Key]
        public short AUTHORIZATION_PARAM_ID { get; set; }
        public short ORGANIZATION_ID { get; set; }
        public string PARAM_NAME { get; set; }
        public string PARAM_VALUE { get; set; }
    }
}