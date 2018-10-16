using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.MERCHANT")]
    public class MERCHANT
    {
        [Key]
        public int MERCHANT_ID { get; set; }

        public int? CHAIN_ID { get; set; }

        public string MERCHANT_CODE { get; set; }

        public string NAME { get; set; }

        public string DBA { get; set; }

        public int? MCG { get; set; }

        public string MCC { get; set; }

        public string SLOGAN { get; set; }

        public string MESSAGE { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public string OTHER_MESSAGE { get; set; }

        public int? PAYMENT_DELAY_TYPE_ID { get; set; }

        public short? PAYMENT_TYPE_VALUE { get; set; }

        public string ACCOUNT_NUMBER { get; set; }

        public int? COUNTRY_CODE_ID { get; set; }

        public int STATUS { get; set; }
    }
}