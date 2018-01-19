using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[CARDPRODUCT]")]
    public class CARDPRODUCT
    {
        [Key]
        public short CARDPRODUCT_ID { get; set; }
        public short ORGANIZATION_ID { get; set; }
        public int ENIGMA_MAIN_KEY_ID { get; set; }
        public string NAME { get; set; }
        public string BIN { get; set; }
        public string CARDPRODUCT_CODE { get; set; }
        public long SEQNO { get; set; }
        public string DESCRIPTION { get; set; }
        public string SERVICE_CODE { get; set; }
        public int BONUSACTIVE { get; set; }
        public int PREPAIDACTIVE { get; set; }
        public int? GIFTACTIVE { get; set; }
        public int ANONYMOUSCARD { get; set; }
        public int CARD_ACTIVATION { get; set; }
        public int BONUSRATE_TYPE { get; set; }
        public decimal BONUSRATE { get; set; }
        public short VALID_MONTH { get; set; }
        public short ALLOWABLE_PIN_TRY_COUNT { get; set; }
        public decimal? TRANSACTION_LIMIT { get; set; }
        public decimal? DAILY_LIMIT { get; set; }
        public int ACQUIRER_ID { get; set; }
        public int? ISSUER_ID { get; set; }
        public decimal? PANLENGTH { get; set; }
        public string ALLOWPAYMENT { get; set; }
        public string RESERVED { get; set; }
        public int EXPIRYDATE_ONCARD { get; set; }
        public decimal? MERCHANT_CONTRIBUTION { get; set; }
        public int? ALLOWABLE_ATC_DIFFERENCE_LIMIT { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
    }
}