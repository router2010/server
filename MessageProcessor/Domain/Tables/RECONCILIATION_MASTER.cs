using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("TRANSACTIONS.[RECONCILIATION_MASTER]")]
    public class RECONCILIATION_MASTER
    {
        [Key]
        public long RECONCILIATION_MASTER_ID { get; set; }
        public int RECONCILIATION_STATUS_ID { get; set; }
        public short? ORGANIZATION_ID { get; set; }
        public int? MERCHANT_ID { get; set; }
        public string TERMINAL_ID { get; set; }
        public long BATCHNO { get; set; }
        public DateTime RECONCILIATION_DATE { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public int? POS_PURCHASE_COUNT { get; set; }
        public decimal? POS_PURCHASE_AMOUNT { get; set; }
        public int? POS_REFUND_COUNT { get; set; }
        public decimal? POS_REFUND_AMOUNT { get; set; }
        public int? POS_LOADBALANCE_COUNT { get; set; }
        public decimal? POS_LOADBALANCE_AMOUNT { get; set; }
        public int? POS_PURCHASE_CANCEL_COUNT { get; set; }
        public decimal? POS_PURCHASE_CANCEL_AMOUNT { get; set; }
        public int? POS_REFUND_CANCEL_COUNT { get; set; }
        public decimal? POS_REFUND_CANCEL_AMOUNT { get; set; }
        public int REWARDO_PURCHASE_COUNT { get; set; }
        public decimal REWARDO_PURCHASE_AMOUNT { get; set; }
        public int REWARDO_REFUND_COUNT { get; set; }
        public decimal REWARDO_REFUND_AMOUNT { get; set; }
        public int? REWARDO_LOADBALANCE_COUNT { get; set; }
        public decimal? REWARDO_LOADBALANCE_AMOUNT { get; set; }
        public int? REWARDO_PURCHASE_CANCEL_COUNT { get; set; }
        public decimal? REWARDO_PURCHASE_CANCEL_AMOUNT { get; set; }
        public int? REWARDO_REFUND_CANCEL_COUNT { get; set; }
        public decimal? REWARDO_REFUND_CANCEL_AMOUNT { get; set; }
    }
}