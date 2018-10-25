using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.TABLE_VERSIONS")]
    public partial class TABLE_VERSIONS
    {
        [Key]
        public int VERSION_ID { get; set; }
        public int TABLE_ID { get; set; }
        public string TABLE_VERSION { get; set; }
    }
}
