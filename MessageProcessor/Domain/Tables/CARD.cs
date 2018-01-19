using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("REWARDO.[CARD]")]
    public class CARD
    {
        [Key]
        public long CARD_ID { get; set; }
        public short ORGANIZATION_ID { get; set; }
        public int MERCHANT_ID { get; set; }
        public long CARDPOOL_ID { get; set; }
        public short CARDPRODUCT_ID { get; set; }
        public long CUSTOMER_ID { get; set; }
        public int? CORPORATECUSTOMER_ID { get; set; }
        public string CARDNO { get; set; }
        public string CARDNO_MASK { get; set; }
        public string CARDNO_HASH { get; set; }
        public byte[] CARDNO_ENCRYPTED { get; set; }
        public string FILENO { get; set; }
        public string NAMEONCARD { get; set; }
        public string PVV { get; set; }
        public int? PINTRYCOUNT { get; set; }
        public DateTime? LAST_WRONG_PIN_TRY_DATE { get; set; }
        public string CARDSEQNO { get; set; }
        public DateTime EXPIRYDATE { get; set; }
        public string MIFARESERIALNO { get; set; }
        public DateTime? CARDPRINTDATE { get; set; }
        public DateTime? CARDDELIVERYDATE { get; set; }
        public int CARDLEVEL { get; set; }
        public DateTime? ACTIVATIONDATE { get; set; }
        public string ACTIVATIONTERMINALID { get; set; }
        public int ACTIVATIONMETHOD { get; set; }
        public bool? TRANSFER { get; set; }
        public decimal? TRANSACTION_LIMIT { get; set; }
        public decimal? DAILY_LIMIT { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
    }
}