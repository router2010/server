using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("HSM.[ENIGMA_DEFAULT_KEYS]")]
    public class ENIGMA_DEFAULT_KEYS
    {
        [Key]
        public int ENIGMA_DEFAULT_KEY_ID { get; set; }
        public int KEY_TYPE { get; set; }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
        public string KEYLMK { get; set; }
        public string KEYCV { get; set; }
        public string DOUBLEKEYLMK { get; set; }
        public string DOUBLEKEYCV { get; set; }
        public string KEYPAIR { get; set; }
        public short? KEYVARIANT { get; set; }
        public DateTime INSERTDATE { get; set; }
        public DateTime? UPDATEDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public int? UPDATEUSER_ID { get; set; }
    }
}
