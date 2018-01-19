using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.BaseModel
{
    public abstract class Response0430Base
    {
        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }

        /// <summary>
        /// Funds requested by the cardholder in the local currency of the Acquirer Processor or source location of the transaction, exclusive of all fees.
        /// Activate transactions will contain an amount of $0.
        /// Load transactions will contain the amount (in local currency) of the value to be loaded to the card.
        /// For prepaid card load transactions at an ATM, DE 004 will contain the full amount of the deposit. This value will not be reduced to include the associated ATM fee for a prepaid card load. 
        /// Surcharges or rebates are not included as part of this amount.
        /// </summary>
        [PropertyField(Seq = 4, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory)]
        public decimal? TransactionAmount { get; set; }

        /// <summary>
        /// exclusive of all fees
        /// Required if transaction and settlement currencies are not the same.
        /// Activate transactions will contain an amount of $0.
        /// PIN change transactions, will contain an amount of $0.
        /// Load transactions, will contain the amount (in settlement currency) of the value to be loaded to the card.
        /// </summary>
        [PropertyField(Seq = 5, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "SETTLEMENT_AMOUNT")]
        public decimal? SettlementAmount { get; set; }

        /// <summary>
        /// Format:MMDDhhmmss
        /// </summary>
        [PropertyField(Seq = 7, MinLength = 10, MaxLength = 10, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.TransactionDateTime, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "TXDATE")]
        public DateTime? TransactionDate { get; set; }

        /// <summary>
        /// CurrencyCode != 840 then required.
        /// Should be returned if received.
        /// Format:aBBBBBBB
        /// a is the decimal position from the right
        /// B is the actual conversion factor
        /// </summary>
        [PropertyField(Seq = 9, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, Format = FieldStringFormat.aBBBBBBB, DatabaseColumnName = "SETTLEMENT_CONVERSION_RATE")]
        public decimal? SettlementConversionRate { get; set; }
        
        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        /// <summary>
        /// Terminal Time
        /// Format:hhmmss 
        /// </summary>
        [PropertyField(Seq = 12, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.hhmmss)]
        public string TransactionTime { get; set; }

        /// <summary>
        /// Terminal Date
        /// Format: MMDD
        /// </summary>
        [PropertyField(Seq = 13, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.MMDD)]
        public DateTime? ShortDate { get; set; }

        /// <summary>
        /// Star Settlement Date
        /// Format:MMDD
        /// </summary>
        [PropertyField(Seq = 15, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.MMDD, DatabaseColumnName = "SETTLEMENT_DATE")]
        public DateTime? SettlementDate { get; set; }


        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction in the currency of Amount, Transaction (DE 004).
        /// For all transactions, Amount, Transaction (DE 004) will contain the transaction amount only without the surcharge or rebate amount. The surcharge amount will be sent out separately in DE 028.
        /// </summary>
        [PropertyField(Seq = 28, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "TRANSACTION_FEE")]
        public decimal? TransactionAmountFee { get; set; }

        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction equal to the Amount, Transaction Fee (DE 028) in the currency of Amount, Settlement (DE 005).
        /// </summary>
        [PropertyField(Seq = 29, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "SETTLEMENT_FEE")]
        public decimal? SettlementAmountFee { get; set; }

        /// <summary>
        /// Position 1-4 Julian date (YDDD), For example: January 15, 2006 = 6015 / Position 5-12 Actual terminal sequence number.
        /// </summary>
        [PropertyField(Seq = 37, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "RET_REFNO")]
        public string PosRefno { get; set; }

        /// <summary>
        /// A code that defines the disposition of a message.
        /// </summary>
        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory)]
        public string ResponseCode { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }

        /// <summary>
        /// Code defining the local currency of the Acquirer. The currency used in Amount, Transaction (DE 004) and Amount, Transaction Fee (DE 028)
        /// </summary>
        [PropertyField(Seq = 49, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "CURRENCY_CODE")]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Code defining the currency of Amount, Settlement (DE 005) and Amount, Settlement Fee (DE 029).
        /// </summary>
        [PropertyField(Seq = 50, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "SETTLEMENT_CURRENCY_CODE")]
        public string SettlementCurrencyCode { get; set; }

        /// <summary>
        /// The data elements contained in the original message, intended to identify a transaction for correction or reversal. These five sub-elements are in fixed length format totaling 42 numerics.Absence of data is indicated by zeros.
        /// </summary>
        [PropertyField(Seq = 61, MinLength = 42, MaxLength = 42, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.OriginalDataElement)]
        public OriginalData OriginalDataElement { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.AlphaNumericSpecial)]
        public AdditionalPrivateData AdditionalPrivateData { get; set; }
    }
}