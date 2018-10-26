using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Serializable]
    [Table("CARDIX.ACQUIRER")]
    public class ACQUIRER 
    {
        [Key]
        public int ACQUIRER_ID { get; set; }

        public string NAME { get; set; }

        public string DISPLAY_NAME { get; set; }

        public string SHORT_NAME { get; set; }

        public string ACQUIRER_CODE { get; set; }

        public DateTime INSERTDATE { get; set; }

        public int INSERTUSER_ID { get; set; }

        public DateTime? LASTUPDATEDATE { get; set; }

        public int? LASTUPDATEUSER_ID { get; set; }

        public int STATUS { get; set; }
    }
}