using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Serializable]
    [Table("CARDIX.CONSTANT")]
    public partial class CONSTANT
    {

        [Key]
        public int CONSTANT_ID { get; set; }

        public string CONSTANT_NAME { get; set; }

        public string CONSTANT_VALUE { get; set; }

        public string CONSTANT_DISPLAY { get; set; }

        public short? DISPLAYORDER { get; set; }

        public string PAGE_TITLE { get; set; }

        public DateTime INSERTDATE { get; set; }

        public int INSERTUSER_ID { get; set; }

        public DateTime? LASTUPDATEDATE { get; set; }

        public int? LASTUPDATEUSER_ID { get; set; }

        public int STATUS { get; set; }
    }
}