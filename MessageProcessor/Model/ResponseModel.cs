using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model
{
    public class ResponseModel
    {
        /// <summary>
        /// Manual PAN enter
        /// </summary>
        [PropertyField(Seq = 2, MinLength = 16, MaxLength = 19, FieldType = FieldFormat.Numeric)]
        public string Pan { get; set; }

        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }

        /// <summary>
        /// Funds requested by the cardholder in the local currency of the Acquirer Processor or source location of the transaction, exclusive of all fees.
        /// Activate transactions will contain an amount of $0.
        /// Load transactions will contain the amount (in local currency) of the value to be loaded to the card.
        /// For prepaid card load transactions at an ATM, DE 004 will contain the full amount of the deposit. This value will not be reduced to include the associated ATM fee for a prepaid card load. 
        /// Surcharges or rebates are not included as part of this amount.
        /// </summary>
        [PropertyField(Seq = 4, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric /*DatabaseColumnName = "TRANSACTION_AMOUNT",*/)]
        public decimal? TransactionAmount { get; set; }

        /// <summary>
        /// exclusive of all fees
        /// Required if transaction and settlement currencies are not the same.
        /// Activate transactions will contain an amount of $0.
        /// PIN change transactions, will contain an amount of $0.
        /// Load transactions, will contain the amount (in settlement currency) of the value to be loaded to the card.
        /// </summary>
        [PropertyField(Seq = 5, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric, DatabaseColumnName = "SETTLEMENT_AMOUNT")]
        public decimal? SettlementAmount { get; set; }

        /// <summary>
        /// exclusive of all fees
        /// Should be returned if received.
        /// Activate transactions, will contain an amount of $0
        /// Load transactions, will contain the amount (in the cardholder's currency) of the value to be loaded to the card
        /// </summary>
        [PropertyField(Seq = 6, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric)]
        public decimal? CardholderBillingAmount { get; set; }

        /// <summary>
        /// Format:MMDDhhmmss
        /// </summary>
        [PropertyField(Seq = 7, MinLength = 10, MaxLength = 10, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.TransactionDateTime, DatabaseColumnName = "TRANSACTION_DATE")]
        public DateTime? TransactionDate { get; set; }

        /// <summary>
        /// CurrencyCode != 840 then required.
        /// Should be returned if received.
        /// Format:aBBBBBBB
        /// a is the decimal position from the right
        /// B is the actual conversion factor
        /// </summary>
        [PropertyField(Seq = 9, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.aBBBBBBB, DatabaseColumnName = "SETTLEMENT_CONVERSION_RATE")]
        public decimal? SettlementConversionRate { get; set; }

        /// <summary>
        /// Should be returned if received.
        /// </summary>
        [PropertyField(Seq = 10, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.aBBBBBBB)]
        public decimal? CardholderBillingConversionRate { get; set; }
        
        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        /// <summary>
        /// Terminal Time
        /// Format:hhmmss 
        /// </summary>
        [PropertyField(Seq = 12, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.hhmmss)]
        public string TransactionTime { get; set; }

        /// <summary>
        /// Terminal Date
        /// Format: MMDD
        /// </summary>
        [PropertyField(Seq = 13, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.MMDD)]
        public DateTime? ShortDate { get; set; }

        /// <summary>
        /// If PAN entered manually then Expiration Date is required.
        /// For EMV™ chip card transactions, DE 14 must be present when a Expiration Date (tag '5F24') is present on the chip, and DE 14 must be absent when an Expiration Date is not present on the chip.
        /// Format YYMM
        /// </summary>
        [PropertyField(Seq = 14, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.YYMM)]
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Star Settlement Date
        /// Format:MMDD
        /// </summary>
        [PropertyField(Seq = 15, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.MMDD, DatabaseColumnName = "SETTLEMENT_DATE")]
        public DateTime? SettlementDate { get; set; }

        /// <summary>
        /// Not required if present return in response message
        /// Required if ConversionRate is present
        /// Format:MMDD
        /// </summary>
        [PropertyField(Seq = 16, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.MMDD, DatabaseColumnName = "CONVERSION_DATE")]
        public DateTime? ConversionDate { get; set; }

        [PropertyField(Seq = 17, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.MMDD)]
        public DateTime? CaptureDate { get; set; }

        /// <summary>
        /// MCC
        /// </summary>
        [PropertyField(Seq = 18, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, DatabaseColumnName = "MERCHANT_TYPE")]
        public string MerchantType { get; set; }

        /// <summary>
        /// The code of the country where the acquiring institution is located
        /// Required if terminal owner operates terminals in multiple countries
        /// retun back if message has
        /// </summary>
        [PropertyField(Seq = 19, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, DatabaseColumnName = "ACQUIRER_COUNTRY_CODE")]
        public string AcquirerInstitutionCountryCode { get; set; }

        /// <summary>
        /// DE 022 must be present for all POS transactions, and is optional (but recommended) for ATM transactions
        /// Required if the Card-Issuer Processor wants to receive this element in a reversal for late or unsolicited response.
        /// For pre-authorized completions: Positions one and two will be sent with a value of ‘00’, indicating ‘unspecified’ mode of entry.
        /// Format: First 2 digit is PAN entry mode, last is PIN capability
        /// Caution:If a chip card is used at a non-chip enabled terminal, the standard values will be present in 022.
        /// </summary>
        [PropertyField(Seq = 22, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.PosConditionCode)]
        public PosEntryMode PosEntryMode { get; set; }

        /// <summary>
        /// Also known as Member number or plastic card number.
        /// If available and Track 2 is not present
        /// </summary>
        [PropertyField(Seq = 23, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, DatabaseColumnName = "CARD_SEQNO")]
        public string CardSeqNo { get; set; }

        [PropertyField(Seq = 25, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.Numeric)]
        public string PosConditionCode { get; set; }

        [PropertyField(Seq = 26, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.Numeric)]
        public string PosPinCaptureCode { get; set; }

        [PropertyField(Seq = 27, MinLength = 1, MaxLength = 1, FieldType = FieldFormat.Numeric)]
        public string AuthorizingIdentificationResponseLength { get; set; }

        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction in the currency of Amount, Transaction (DE 004).
        /// For all transactions, Amount, Transaction (DE 004) will contain the transaction amount only without the surcharge or rebate amount. The surcharge amount will be sent out separately in DE 028.
        /// </summary>
        [PropertyField(Seq = 28, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, DatabaseColumnName = "TRANSACTION_FEE")]
        public decimal? TransactionAmountFee { get; set; }

        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction equal to the Amount, Transaction Fee (DE 028) in the currency of Amount, Settlement (DE 005).
        /// </summary>
        [PropertyField(Seq = 29, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, DatabaseColumnName = "SETTLEMENT_FEE")]
        public decimal? SettlementAmountFee { get; set; }

        /// <summary>
        /// Code identifying the acquiring institution (e.g., merchant bank) or its agent.
        /// </summary>
        [PropertyField(Seq = 32, MinLength = 0, MaxLength = 11, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.AcquirerInstitutionIdentificationCode, DatabaseColumnName = "ACQUIRER_INSTITION_ID_CODE")]
        public string AcquirerInstitutionIdCode { get; set; }

        [PropertyField(Seq = 33, MinLength = 0, MaxLength = 11, FieldType = FieldFormat.Numeric)]
        public string AcquirerProcessorEntity { get; set; }

        ///// <summary>
        ///// The information encoded on Track 2 of the magnetic stripe,excluding beginning and end sentinels and LRC characters
        ///// If transaction is tokenized, this field carries the Token PAN.
        ///// Caution:Required if card track data is electronically captured.
        ///// For EMV™ transactions, this data must be populated from the Chip, not the Magnetic Stripe.
        ///// </summary>
        //[PropertyField(Seq = 35, MinLength = 0, MaxLength = 37, FieldType = FieldFormat.AlphaNumericSpecial)]
        //public Track2 Track2 { get; set; }

        /// <summary>
        /// Position 1-4 Julian date (YDDD), For example: January 15, 2006 = 6015 / Position 5-12 Actual terminal sequence number.
        /// </summary>
        [PropertyField(Seq = 37, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.AlphaNumeric, DatabaseColumnName = "RET_REFNO")]
        public string PosRefno { get; set; }

        /// <summary>
        /// Response identification assigned by the issuing institution.
        /// </summary>
        [PropertyField(Seq = 38, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.AlphaNumeric)]
        public string AuthCode { get; set; }

        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.AlphaNumeric)]
        public string ResponseCode { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }

        /// <summary>
        /// do not return back to Acquirer
        /// </summary>
        [PropertyField(Seq = 42, MinLength = 15, MaxLength = 15, FieldType = FieldFormat.AlphaNumeric, DatabaseColumnName = "MERCHANT_CODE")]
        public string MerchantId { get; set; }

        /// <summary>
        /// Positions 1-23 Address
        /// Positions 24-36 City
        /// Positions 37-38 State
        /// Positions 39-40 Country
        /// </summary>
        [PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = FieldFormat.AlphaNumericSpecial, Format = FieldStringFormat.MerchantLocation)]
        public MerchantLocation MerchantLocation { get; set; }

        /// <summary>
        /// Code defining the local currency of the Acquirer. The currency used in Amount, Transaction (DE 004) and Amount, Transaction Fee (DE 028)
        /// </summary>
        [PropertyField(Seq = 44, MinLength = 0, MaxLength = 25, FieldType = FieldFormat.AlphaNumeric)]
        public string AdditionalResponseData { get; set; }

        /// <summary>
        /// Must be returned in the response if received in the request.
        /// </summary>
        [PropertyField(Seq = 45, MinLength = 0, MaxLength = 76, FieldType = FieldFormat.AlphaNumericSpecial)]
        public Track1 Track1 { get; set; }

        [PropertyField(Seq = 46, MinLength = 0, MaxLength = 88, FieldType = FieldFormat.AlphaNumericSpecial)]
        public string InterchangeFees { get; set; }

        [PropertyField(Seq = 47, MinLength = 0, MaxLength = 999, FieldType = FieldFormat.AlphaNumericSpecial)]
        public string NationalAdditionalData { get; set; }

        [PropertyField(Seq = 48, MinLength = 0, MaxLength = 25, FieldType = FieldFormat.AlphaNumericSpecial, DatabaseColumnName = "MERCHANT_NAME")]
        public string MerchantName { get; set; }

        /// <summary>
        /// Code defining the local currency of the Acquirer. The currency used in Amount, Transaction (DE 004) and Amount, Transaction Fee (DE 028)
        /// </summary>
        [PropertyField(Seq = 49, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, DatabaseColumnName = "CURRENCY_CODE")]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Code defining the currency of Amount, Settlement (DE 005) and Amount, Settlement Fee (DE 029).
        /// </summary>
        [PropertyField(Seq = 50, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, DatabaseColumnName = "SETTLEMENT_CURRENCY_CODE")]
        public string SettlementCurrencyCode { get; set; }

        /// <summary>
        /// Should be returned if received.
        /// </summary>
        [PropertyField(Seq = 51, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.AlphaNumeric)]
        public string CardholderBillingCurrencyCode { get; set; }

        /// <summary>
        /// Binary, 8 bytes, or 16 hex bytes if numeric packing option not set
        /// Required if device accepts PIN data.
        /// </summary>
        [PropertyField(Seq = 52, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Binary)]
        public byte[] PinData { get; set; }

        [PropertyField(Seq = 54, MinLength = 0, MaxLength = 120, FieldType = FieldFormat.AlphaNumeric)]
        public AdditionalAmount AdditionalAmount { get; set; }

        //[PropertyField(Seq = 55, MinLength = 0, MaxLength = 88, FieldType = FieldFormat.AlphaNumericSpecial)]
        //public string AdditionalFees { get; set; }

        [PropertyField(Seq = 55, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.Binary, Format = FieldStringFormat.ICC)]
        public IccContainer IccData { get; set; }

        [PropertyField(Seq = 56, MinLength = 0, MaxLength = 88, FieldType = FieldFormat.AlphaNumericSpecial)]
        public string ReplacementAdditionalFees { get; set; }

        /// <summary>
        /// Format: Day,Hour,Minute
        /// Authorization life cycle – a value in calendar days, hours, or minutes which defines the time period for which an Acquirer is requesting guarantee of funds.
        /// </summary>
        [PropertyField(Seq = 57, MinLength = 0, MaxLength = 3, FieldType = FieldFormat.Numeric)]
        public string AuthorizationLifeCycle { get; set; }

        /// <summary>
        /// DE 058 must be present for all transactions.
        /// Provides additional information regarding the disposition of the transaction, customer, terminal.
        /// If acquiring terminal device supports EMV™, Acquirer processor must send DE 058 with a length of 11 to include Terminal Input Capability.
        /// If the terminal is capable of supporting EMV™ transactions, but the card is not EMV™-capable, then the transaction should be sent with a DE 058.11 Terminal Input Capability value of ‘5’, ‘M’, ‘T’, or ‘U’ (depending on terminal capabilities) - as doing so will denote that the terminal was EMV™-capable even though the card was not.
        /// </summary>
        [PropertyField(Seq = 58, MinLength = 0, MaxLength = 11, FieldType = FieldFormat.AlphaNumeric, Format = FieldStringFormat.NationalPointOfService)]
        public NationalPointOfService NationalPointOfService { get; set; }

        [PropertyField(Seq = 59, MinLength = 0, MaxLength = 17, FieldType = FieldFormat.AlphaNumericSpecial)]
        public string NationalPointOfServiceGeographicData { get; set; }

        /// <summary>
        /// Defines the reversal and/or advice reason codes.
        /// For Reversal; Position 1 > 3,4 or 9
        /// For Advice; Pre-Authorization request or financial transaction advice > 24
        /// </summary>
        [PropertyField(Seq = 60, MinLength = 0, MaxLength = 6, FieldType = FieldFormat.AlphaNumericSpecial, Format = FieldStringFormat.AdviceReversalCode)]
        public AdviceReversalCode AdviceReversalCode { get; set; }

        ///// <summary>
        ///// Required if received in request. send in response
        ///// </summary>
        //[PropertyField(Seq = 61, MinLength = 0, MaxLength = 100, FieldType = FieldFormat.AlphaNumericSpecial, DatabaseColumnName = "ACQUIRER_TRANSPORT_DATA")]
        //public string AcqirerTransportData { get; set; }

        /// <summary>
        /// The data elements contained in the original message, intended to identify a transaction for correction or reversal. These five sub-elements are in fixed length format totaling 42 numerics.Absence of data is indicated by zeros.
        /// </summary>
        [PropertyField(Seq = 61, MinLength = 42, MaxLength = 42, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.OriginalDataElement)]
        public OriginalData OriginalDataElement { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.AlphaNumericSpecial)]
        public AdditionalPrivateData AdditionalPrivateData { get; set; }
    }
}