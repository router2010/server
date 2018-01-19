using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("TRANSACTIONS.[AUTHORIZATION]")]
    public class AUTHORIZATION
    {
        [Key]
        public long AUTHORIZATION_ID { get; set; }
        public string MTI { get; set; }
        public string PROCESSING_CODE { get; set; }
        public string AUTHCODE { get; set; }
        public string RET_REFNO { get; set; }
        public string STAN { get; set; }
        public short RECINDEX { get; set; }
        public string NETWORK_IDENTIFIER { get; set; }
        public string POS_ENTRY_MODE { get; set; }
        public string ADVICE_REVERSAL_CODE { get; set; }
        public short? ISSUER_BANK_ID { get; set; }
        public short? ACQUIRER_BANK_ID { get; set; }
        public string FROM_ACCOUNT { get; set; }
        public string TO_ACCOUNT { get; set; }
        public string MATCHED { get; set; }
        public DateTime? MATCHED_DATE { get; set; }
        public short? ORGANIZATION_ID { get; set; }
        public int? CAMPAIGN_ID { get; set; }
        public short? CARDPRODUCT_ID { get; set; }
        public long? CUSTOMER_ID { get; set; }
        public long? CARD_ID { get; set; }
        public string CARDNO_HASH { get; set; }
        public string EXPIRATION_DATE { get; set; }
        public string CURRENCY_CODE { get; set; }
        public short OPERATION_CODE { get; set; }
        public string CANCEL_TYPE { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public DateTime TRANSACTION_HOST_DATE { get; set; }
        public DateTime TRANSACTION_UTC_DATE { get; set; }
        public decimal? TRANSACTION_AMOUNT { get; set; }
        public decimal? TRANSACTION_LIMIT { get; set; }
        public decimal? REMAIN_TRANSACTION_LIMIT { get; set; }
        public decimal? DAILY_LIMIT { get; set; }
        public decimal? REMAIN_DAILY_LIMIT { get; set; }
        public decimal? REDEEM_BONUS { get; set; }
        public decimal? TRANSACTION_FEE { get; set; }
        public decimal? DISCOUNT_AMOUNT { get; set; }
        public decimal? AWARD_BONUS { get; set; }
        public decimal? CARD_PRODUCT_BONUS { get; set; }
        public decimal? MERCHANT_BONUS { get; set; }
        public decimal? CURRENT_BALANCE { get; set; }
        public decimal? BONUS_BALANCE { get; set; }
        public decimal? CONVERSION_RATE { get; set; }
        public decimal? SETTLEMENT_AMOUNT { get; set; }
        public decimal? SETTLEMENT_FEE { get; set; }
        public string SETTLEMENT_CURRENCY_CODE { get; set; }
        public DateTime? SETTLEMENT_DATE { get; set; }
        public string RESPONSE_CODE { get; set; }
        public string INTERNAL_RESPONSE_CODE { get; set; }
        public string INTERNAL_ERROR_MESSAGE { get; set; }
        public string ACQUIRER_INSTITION_ID_CODE { get; set; }
        public string SPONSOR_ID { get; set; }
        public string ACQUIRER_COUNTRY_CODE { get; set; }
        public string MERCHANT_ID { get; set; }
        public string MERCHANT_NAME { get; set; }
        public string MERCHANT_TYPE { get; set; }
        public string MERCHANT_ADDRESS { get; set; }
        public string MERCHANT_CITY { get; set; }
        public string MERCHANT_STATE { get; set; }
        public string MERCHANT_COUNTRY { get; set; }
        public string TERMINAL_ID { get; set; }
        public short? RFM_COUNT { get; set; }
        public int? BATCHNO { get; set; }
        public int? SEQNO { get; set; }
        public decimal? COMMISSION_RATE { get; set; }
        public decimal? CARDTYPE_BONUS_RATE { get; set; }
        public int? CARDTYPE_BONUS_TYPE { get; set; }
        public decimal? MERCHANT_BONUS_RATE { get; set; }
        public int? MERCHANT_BONUS_TYPE { get; set; }
        public int? CAMPAIGN_BONUSTYPE { get; set; }
        public decimal? CAMPAIGN_BONUS_RATE { get; set; }
        public decimal? CAMPAIGN_FLAT_BONUS { get; set; }
        public DateTime? PREAUT_RELEASE_DATE { get; set; }
        public short INSTALLMENT_COUNT { get; set; }
        public bool OFFLINE_FLAG { get; set; }
        public bool WARNING_FLAG { get; set; }
        public bool PIN_FLAG { get; set; }
        public string TXSOURCE_ID { get; set; }
        public short? ORG_OPERATION_CODE { get; set; }
        public string ORG_REQUEST_MTI { get; set; }
        public string ORG_STAN { get; set; }
        public DateTime? ORG_TRANSACTION_DATE { get; set; }
        public string ORG_ACQIRING_INSTITUTION_ID_CODE { get; set; }
        public string ORG_SPONSOR_ID { get; set; }
        public string ORG_ISSUER_TRACE_DATA { get; set; }
        public short? RECONCILIATION_STATUS { get; set; }
        public int CHECKSUM { get; set; }
        public decimal? CARDPRODUCT_MERCHANT_CONTRIBUTION { get; set; }
        public decimal? CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION { get; set; }
        public decimal? TOTAL_MERCHANT_CONTRIBUTION { get; set; }
    }
}