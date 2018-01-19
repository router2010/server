using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[MERCHANT_CARDTYPE_PERMISSION]")]
    public class MERCHANT_CARDTYPE_PERMISSION
    {
        [Key]
        public long MERCHANT_CARDTYPE_PERMISSION_ID { get; set; }
        public int MERCHANT_ID { get; set; }
        public short CARDPRODUCT_ID { get; set; }
        public int BONUSRATE_TYPE { get; set; }
        public decimal ADDITIONALBONUSRATE { get; set; }
        public int COLLECTBONUSACTIVE { get; set; }
        public int REDEEMBONUSACTIVE { get; set; }
        public int USEPREPAIDACTIVE { get; set; }
        public int LOADPREPAIDACTIVE { get; set; }
        public int REFUND { get; set; }
        public int CANCELATTION { get; set; }
        public int CAMPAIGN_ACTIVE { get; set; }
        public short? BONUS_EXPIRATION_DAY { get; set; }
        public decimal? MERCHANT_CONTRIBUTION { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
    }
}