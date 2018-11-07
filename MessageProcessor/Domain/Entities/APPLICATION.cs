using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.APPLICATION")]
    public partial class APPLICATION 
    {
        [Key]
        public int APPLICATION_ID { get; set; }

        public string APPLICATION_DISPLAY_NAME { get; set; }

        public string APPLICATION_VERSION { get; set; }

        public string APPLICATION_VERSION_NAME { get; set; }

        public string APPLICATION_FILENAME { get; set; }

        public byte[] APPLICATION_DATA { get; set; }

        public string APPLICATION_CHECKSUM { get; set; }

    }
}
