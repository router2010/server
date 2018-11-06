using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Serializable]
    [Table("CARDIX.PERMISSION_DATA")]
    public partial class PERMISSION_DATA
    {
        [Key]
        public int PERMISSION_DATA_ID { get; set; }

        public int OBJECTTYPE_ID { get; set; }

        public int OBJECT_ID { get; set; }

        public int PERMISSION_ID { get; set; }
         
        public byte[] VALUE { get; set; }

        public DateTime INSERTDATE { get; set; }

        public int? INSERTUSER_ID { get; set; } 
    }
}