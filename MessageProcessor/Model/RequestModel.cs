using System;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Dtos;
using Verisoft.CardixNET.TMS.Helper.TLV;

namespace Verisoft.CardixNET.TMS.Model
{
    public class RequestModel
    {
        /// <summary>
        /// Manual PAN enter
        /// </summary>
        [PropertyField(Seq = 2, MinLength = 16, MaxLength = 19, FieldType = Enums.FieldFormat.Numeric)]
        public string Pan { get; set; }

        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = Enums.FieldFormat.Numeric, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }

        /// <summary>
        /// Funds requested by the cardholder in the local currency of the Acquirer Processor or source location of the transaction, exclusive of all fees.
        /// Activate transactions will contain an amount of $0.
        /// Load transactions will contain the amount (in local currency) of the value to be loaded to the card.
        /// For prepaid card load transactions at an ATM, DE 004 will contain the full amount of the deposit. This value will not be reduced to include the associated ATM fee for a prepaid card load. 
        /// Surcharges or rebates are not included as part of this amount.
        /// </summary>
        [PropertyField(Seq = 4, MinLength = 12, MaxLength = 12, FieldType = Enums.FieldFormat.Numeric)]
        public decimal? TransactionAmount { get; set; }

        /// <summary>
        /// Format:MMDDhhmmss
        /// </summary>
        [PropertyField(Seq = 7, MinLength = 10, MaxLength = 10, FieldType = Enums.FieldFormat.Numeric, Format = Enums.FieldStringFormat.TransactionDateTime, DatabaseColumnName = "TRANSACTION_DATE")]
        public DateTime? TransactionDate { get; set; }

        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = Enums.FieldFormat.Numeric, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        /// <summary>
        /// Terminal Time
        /// Format:hhmmss 
        /// </summary>
        [PropertyField(Seq = 12, MinLength = 6, MaxLength = 6, FieldType = Enums.FieldFormat.Numeric, Format = Enums.FieldStringFormat.hhmmss)]
        public string TransactionTime { get; set; }

        /// <summary>
        /// Terminal Date
        /// Format: MMDD
        /// </summary>
        [PropertyField(Seq = 13, MinLength = 4, MaxLength = 4, FieldType = Enums.FieldFormat.Numeric, Format = Enums.FieldStringFormat.MMDD)]
        public DateTime? ShortDate { get; set; }

        /// <summary>
        /// DE 022 must be present for all POS transactions, and is optional (but recommended) for ATM transactions
        /// Required if the Card-Issuer Processor wants to receive this element in a reversal for late or unsolicited response.
        /// For pre-authorized completions: Positions one and two will be sent with a value of ‘00’, indicating ‘unspecified’ mode of entry.
        /// Format: First 2 digit is PAN entry mode, last is PIN capability
        /// Caution:If a chip card is used at a non-chip enabled terminal, the standard values will be present in 022.
        /// </summary>
        [PropertyField(Seq = 22, MinLength = 3, MaxLength = 3, FieldType = Enums.FieldFormat.Numeric, Format = Enums.FieldStringFormat.PosConditionCode, DatabaseColumnName = "TRANSACTION_POS_ENTRY_MODE")]
        public PosEntryMode PosEntryMode { get; set; }

        [PropertyField(Seq = 24, MinLength = 3, MaxLength = 3, FieldType = Enums.FieldFormat.Numeric)]
        public string NetworkInternationalIdentifier { get; set; }

        [PropertyField(Seq = 25, MinLength = 2, MaxLength = 2, FieldType = Enums.FieldFormat.Numeric)]
        public string PosConditionCode { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = Enums.FieldFormat.AlphaNumeric, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }

        /// <summary>
        /// do not return back to Acquirer
        /// </summary>
        [PropertyField(Seq = 42, MinLength = 15, MaxLength = 15, FieldType = Enums.FieldFormat.AlphaNumeric, DatabaseColumnName = "MERCHANT_ID")]
        public string MerchantId { get; set; }

        [PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Format = Enums.FieldStringFormat.MerchantLocation)]
        public DeviceDetail DeviceDetail { get; set; }

        /// <summary>
        /// Code defining the local currency of the Acquirer. The currency used in Amount, Transaction (DE 004) and Amount, Transaction Fee (DE 028)
        /// </summary>
        [PropertyField(Seq = 49, MinLength = 3, MaxLength = 3, FieldType = Enums.FieldFormat.Numeric, DatabaseColumnName = "CURRENCY_CODE")]
        public string CurrencyCode { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Condition = Enums.PropertyCondition.Mandatory)]
        public TLV AdditionalPrivateData { get; set; }
    }
}