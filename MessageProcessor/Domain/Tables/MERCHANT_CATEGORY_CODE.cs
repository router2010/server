using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[MERCHANT_CATEGORY_CODE]")]
    public class MERCHANT_CATEGORY_CODE
    {
        [Key]
        public int MERCHANT_CATEGORY_CODE_ID { get; set; }
        public int? MERCHANT_CATEGORY_GROUP_ID { get; set; }
        public string CATEGORYCODE { get; set; }
        public string NAME { get; set; }
    }
}