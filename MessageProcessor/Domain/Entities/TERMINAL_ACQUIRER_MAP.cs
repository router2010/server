using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Serializable]
    [Table("CARDIX.TERMINAL_ACQUIRER_MAP")]
    public partial class TERMINAL_ACQUIRER_MAP
    {
        [Key]
        public int TERMINAL_ACQUIRER_MAP_ID { get; set; }

        public int TERMINAL_ID { get; set; }

        public int ACQUIRER_ID { get; set; }

        public string ACQUIRER_TERMINAL_CODE { get; set; }

        public string ACQUIRER_MERCHANT_NO { get; set; }

        public int BRAND_SHARE { get; set; }

        public string RECEIPT_CODE { get; set; }

        public string MERCHANT_SLIP_NAME { get; set; }

        public string MERCHANT_SLIP_ADDRESS { get; set; }

        public string MERCHANT_CITY { get; set; }

        public string MERCHANT_PHONE { get; set; }

        public string POST_CODE { get; set; }

        public int MCG { get; set; }

        public string MCC { get; set; }

        public int? TRANSACTION_CATEGORY_CODE_ID { get; set; }

        public string TCC { get; set; }

        public string TERMINAL_SUPPORT_PHONE { get; set; }

        public string TERMINAL_AUTORISATION_PHONE { get; set; }

        public string SOCIAL_SECURITY_NUMBER { get; set; }

        public string TAXNUMBER { get; set; }

        public string TAXOFFICE { get; set; }

        public string RFU { get; set; }

        public decimal? DOKTOR_POS_KDV_ORANI { get; set; }

        public decimal? DOKTOR_POS_STOPAJ_ORANI { get; set; }

        public decimal? OFFLINE_SURCHARGE_ORANI { get; set; }

        public string DEFAULT_CURRENCY { get; set; }

        public decimal? SALE_MINIMUM_AMOUNT { get; set; }

        public decimal? SALE_MAXIMUM_AMOUNT { get; set; }

        public int? SALE_MAXIMUM_COUNT { get; set; }

        public decimal? SALE_DAILY_MAXIMUM_AMOUNT { get; set; }

        public int? SALE_DAILY_MAXIMUM_COUNT { get; set; }

        public decimal? CANCEL_MINIMUM_AMOUNT { get; set; }

        public decimal? CANCEL_MAXIMUM_AMOUNT { get; set; }

        public int? CANCEL_MAXIMUM_COUNT { get; set; }

        public decimal? CANCEL_DAILY_MAXIMUM_AMOUNT { get; set; }

        public int? CANCEL_DAILY_MAXIMUM_COUNT { get; set; }

        public decimal? RETURN_MINIMUM_AMOUNT { get; set; }

        public decimal? RETURN_MAXIMUM_AMOUNT { get; set; }

        public int? RETURN_MAXIMUM_COUNT { get; set; }

        public decimal? RETURN_DAILY_MAXIMUM_AMOUNT { get; set; }

        public int? RETURN_DAILY_MAXIMUM_COUNT { get; set; }

        public DateTime INSERTDATE { get; set; }

        public int INSERTUSER_ID { get; set; }

        public DateTime? LASTUPDATEDATE { get; set; }

        public int? LASTUPDATEUSER_ID { get; set; }

        public int STATUS { get; set; }
    }
}