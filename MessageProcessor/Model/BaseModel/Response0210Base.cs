using System;
using System.Runtime.Serialization;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.BaseModel
{
    public abstract class Response0210Base
    {
        [PropertyField(Seq = 2, MinLength = 16, MaxLength = 19, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional)]
        public string Pan { get; set; }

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
        /// Should be returned if received.
        /// </summary>
        [PropertyField(Seq = 6, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional)]
        public decimal? CardholderBillingAmount { get; set; }

        /// <summary>
        /// CurrencyCode != 840 then required.
        /// Should be returned if received.
        /// Format:aBBBBBBB
        /// a is the decimal position from the right
        /// B is the actual conversion factor
        /// </summary>
        [PropertyField(Seq = 9, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, Format = FieldStringFormat.aBBBBBBB, DatabaseColumnName = "SETTLEMENT_CONVERSION_RATE")]
        public decimal? SettlementConversionRate { get; set; }

        /// <summary>
        /// Should be returned if received.
        /// </summary>
        [PropertyField(Seq = 10, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, Format = FieldStringFormat.aBBBBBBB)]
        public decimal? CardholderBillingConversionRate { get; set; }
        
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
        /// If PAN entered manually then Expiration Date is required.
        /// For EMV™ chip card transactions, DE 14 must be present when a Expiration Date (tag '5F24') is present on the chip, and DE 14 must be absent when an Expiration Date is not present on the chip.
        /// Format YYMM
        /// </summary>
        [PropertyField(Seq = 14, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Optional, Format = FieldStringFormat.YYMM)]
        public DateTime? ExpirationDate { get; set; }
        
        [PropertyField(Seq = 15, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.MMDD, DatabaseColumnName = "SETTLEMENT_DATE")]
        public DateTime? SettlementDate { get; set; }

        /// <summary>
        /// Not required if present return in response message
        /// Required if ConversionRate is present
        /// Format:MMDD
        /// </summary>
        [PropertyField(Seq = 16, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Conditional, Format = FieldStringFormat.MMDD, DatabaseColumnName = "CONVERSION_DATE")]
        public DateTime? ConversionDate { get; set; }

        [PropertyField(Seq = 17, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Format = FieldStringFormat.MMDD, Condition = PropertyCondition.Optional)]
        public DateTime? CaptureDate { get; set; }

        //TODO:Field açıklmasında zorunlu, mesaj açıklamasında zorunlu görünmüyor.
        /// <summary>
        /// MCC
        /// </summary>
        [PropertyField(Seq = 18, MinLength = 4, MaxLength = 4, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Optional, DatabaseColumnName = "MERCHANT_TYPE")]
        public string MerchantType { get; set; }

        /// <summary>
        /// The code of the country where the acquiring institution is located
        /// Required if terminal owner operates terminals in multiple countries
        /// retun back if message has
        /// </summary>
        [PropertyField(Seq = 19, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Optional, DatabaseColumnName = "ACQUIRER_COUNTRY_CODE")]
        public string AcquirerInstitutionCountryCode { get; set; }

        /// <summary>
        /// Also known as Member number or plastic card number.
        /// If available and Track 2 is not present
        /// </summary>
        [PropertyField(Seq = 23, MinLength = 3, MaxLength = 3, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Optional, DatabaseColumnName = "CARD_SEQNO")]
        public string CardSeqNo { get; set; }

        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction in the currency of Amount, Transaction (DE 004).
        /// For all transactions, Amount, Transaction (DE 004) will contain the transaction amount only without the surcharge or rebate amount. The surcharge amount will be sent out separately in DE 028.
        /// </summary>
        [PropertyField(Seq = 28, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "TRANSACTION_FEE")]
        public decimal? TransactionAmountFee { get; set; }

        /// <summary>
        /// Convenience fee charged by the Acquirer Processor for a transaction equal to the Amount, Transaction Fee (DE 028) in the currency of Amount, Settlement (DE 005).
        ///  </summary>
        [PropertyField(Seq = 29, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Optional, DatabaseColumnName = "SETTLEMENT_FEE")]
        public decimal? SettlementAmountFee { get; set; }

        /// <summary>
        /// Code identifying the acquiring institution (e.g., merchant bank) or its agent.
        /// </summary>
        [PropertyField(Seq = 32, MinLength = 0, MaxLength = 11, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.AcquirerInstitutionIdentificationCode, DatabaseColumnName = "ACQUIRER_INSTITION_ID_CODE")]
        public string AcquirerInstitutionIdCode { get; set; }

        /// <summary>
        /// The information encoded on Track 2 of the magnetic stripe,excluding beginning and end sentinels and LRC characters
        /// If transaction is tokenized, this field carries the Token PAN.
        /// Caution:Required if card track data is electronically captured.
        /// For EMV™ transactions, this data must be populated from the Chip, not the Magnetic Stripe.
        /// </summary>
        [PropertyField(Seq = 35, MinLength = 0, MaxLength = 37, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Conditional)]
        public Track2 Track2 { get; set; }

        /// <summary>
        /// Position 1-4 Julian date (YDDD), For example: January 15, 2006 = 6015 / Position 5-12 Actual terminal sequence number.
        /// </summary>
        [PropertyField(Seq = 37, MinLength = 12, MaxLength = 12, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "RET_REFNO")]
        public string PosRefno { get; set; }

        /// <summary>
        /// Response identification assigned by the issuing institution.
        /// </summary>
        [PropertyField(Seq = 38, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Optional)]
        public string AuthCode { get; set; }

        /// <summary>
        /// A code that defines the disposition of a message.
        /// </summary>
        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory)]
        public string ResponseCode { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }

        ///// <summary>
        ///// do not return back to Acquirer
        ///// </summary>
        //[PropertyField(Seq = 42, MinLength = 15, MaxLength = 15, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Optional, DatabaseColumnName = "MERCHANT_ID")]
        //public string MerchantId { get; set; }

        ///// <summary>
        ///// Positions 1-23 Address
        ///// Positions 24-36 City
        ///// Positions 37-38 State
        ///// Positions 39-40 Country
        ///// </summary>
        //[PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Optional, Format = FieldStringFormat.MerchantLocation)]
        //public MerchantLocation MerchantLocation { get; set; }

        /// <summary>
        /// Code defining the local currency of the Acquirer. The currency used in Amount, Transaction (DE 004) and Amount, Transaction Fee (DE 028)
        /// </summary>
        [PropertyField(Seq = 44, MinLength = 0, MaxLength = 25, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional)]
        public string AdditionalResponseData { get; set; }

        /// <summary>
        /// Must be returned in the response if received in the request.
        /// </summary>
        [PropertyField(Seq = 45, MinLength = 0, MaxLength = 76, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Conditional)]
        public Track1 Track1 { get; set; }

        [PropertyField(Seq = 48, MinLength = 0, MaxLength = 25, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Optional, DatabaseColumnName = "MERCHANT_NAME")]
        public string MerchantName { get; set; }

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

        [PropertyField(Seq = 54, MinLength = 0, MaxLength = 120, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional)]
        public AdditionalAmount AdditionalAmount { get; set; }

        /// <summary>
        /// Used to carry EMV™ Chip Data.  Will contain multiple chip data tags with associated data in tagged-data sub-element(s) and will contain binary data, hexadecimal digits, numeric and alphanumeric characters. With the use of data tags, each sub-element can be placed in any order.
        /// DE 106 must be present in request messages when DE 022 POS Entry Mode = ‘05’ (Integrated Circuit Card) or ‘07’ (Contactless chip transaction originated using chip data rules as defined by EMV™).
        /// DE 014 - For EMV™ Chip Card transactions, DE 014 must be present when an Expiration Date (Tag ‘5F24’) is present on the chip, and DE 014 must be absent when an Expiration Date is not present on the chip. To comply with PCI data logging requirements, only DE 014 should be sent by Acquirers. Tag ‘5F24’ should not be passed
        /// DE 022 - For EMV™ Chip Card transactions, PAN Entry Mode must be ‘05’ or ‘07’.
        /// </summary>
        [PropertyField(Seq = 55, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.Binary, Condition = PropertyCondition.Conditional, Format = FieldStringFormat.ICC)]
        public IccContainer IccData { get; set; }

        /// <summary>
        /// DE 058 must be present for all transactions.
        /// Provides additional information regarding the disposition of the transaction, customer, terminal.
        /// If acquiring terminal device supports EMV™, Acquirer processor must send DE 058 with a length of 11 to include Terminal Input Capability.
        /// If the terminal is capable of supporting EMV™ transactions, but the card is not EMV™-capable, then the transaction should be sent with a DE 058.11 Terminal Input Capability value of ‘5’, ‘M’, ‘T’, or ‘U’ (depending on terminal capabilities) - as doing so will denote that the terminal was EMV™-capable even though the card was not.
        /// </summary>
        [PropertyField(Seq = 58, MinLength = 0, MaxLength = 11, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.NationalPointOfService)]
        public NationalPointOfService NationalPointOfService { get; set; }

        [PropertyField(Seq = 59, MinLength = 0, MaxLength = 17, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Conditional)]
        public string NationalPointOfServiceGeographicData { get; set; }

        /// <summary>
        /// Required if received in request. send in response
        /// </summary>
        [PropertyField(Seq = 61, MinLength = 0, MaxLength = 100, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Optional, DatabaseColumnName = "ACQUIRER_TRANSPORT_DATA")]
        public string AcqirerTransportData { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.AlphaNumericSpecial)]
        public AdditionalPrivateData AdditionalPrivateData { get; set; }
    }
}