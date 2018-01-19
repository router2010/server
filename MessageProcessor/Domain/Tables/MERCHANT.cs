using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[MERCHANT]")]
    public class MERCHANT
    {
        [Key]
        public int MERCHANT_ID { get; set; }
        public short ORGANIZATION_ID { get; set; }
        public int MERCHANTTYPE_ID { get; set; }
        public int? MERCHANT_GROUP_ID { get; set; }
        public string CATEGORYCODE { get; set; }
        public string NAME { get; set; }
        public string MERCHANTCODE { get; set; }
        public DateTime AGREEMENTDATE { get; set; }
        public TimeSpan STOREOPENINGTIME { get; set; }
        public TimeSpan STORECLOSINGTIME { get; set; }
        public int CONTACTMETHOD { get; set; }
        public string TAX_NAME { get; set; }
        public string TAX_NO { get; set; }
        public decimal? COMMISSION_RATE { get; set; }
        public int? BALANCE_PAYMENTPLAN_TYPE_ID { get; set; }
        public short? DAY { get; set; }
        public string CURRENCY_CODE { get; set; }
        public bool ISWEBMERCHANT { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
    }
}