using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.CURRENCY")]
    public class CURRENCY
    {
        [Key]
        public int CURRENCY_ID { get; set; }

        public string NAME { get; set; }

        public string ALPHABETICCODE { get; set; }

        public string NUMERICCODE { get; set; }

        public string MINORUNIT { get; set; }

        public string ISFUNDYESNO { get; set; }
    }
}