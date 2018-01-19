using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{ 
    [Table("HSM.[HSMPARAM]")]
    public class HSMPARAM
    {
        [Key]
        public int HSM_ID { get; set; }
        public string NAME { get; set; }
        public int HEADER_LENGTH { get; set; }
        public string IP { get; set; }
        public int PORT { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
    }
}