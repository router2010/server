using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities
{
    [Table("[RESPONSE].RESPONSE_DATA")]
    public class RESPONSE_DATA
    {
        [Key]
        public int RESPONSE_DATA_ID { get; set; }

        public int? TERMINAL_ID { get; set; }
        public int TABLE_TYPE_ID { get; set; }
        public int PART { get; set; }
        public byte[] DATA { get; set; }
        public int DATA_LENGHT { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
    }
}