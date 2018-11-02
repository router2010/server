using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.APPLICATION")]
    public partial class APPLICATION 
    {
        [Key]
        public int APP_ID { get; set; }

        public string APP_DISPLAY_NAME { get; set; }

        public string APP_VERSION { get; set; }

        public string APP_VERSION_NAME { get; set; }

        public string APP_FILENAME { get; set; }

        public byte[] APP_DATA { get; set; }

        public string APP_CHECKSUM { get; set; }

    }
}
