using System;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Dtos;
using Verisoft.CardixNET.TMS.Helper.TLV;

namespace Verisoft.CardixNET.TMS.Model
{
    public class RequestModel
    {
        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = Enums.FieldFormat.Numeric, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }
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

        [PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Format = Enums.FieldStringFormat.MerchantLocation)]
        public DeviceDetail DeviceDetail { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Condition = Enums.PropertyCondition.Mandatory)]
        public TLV AdditionalPrivateData { get; set; }
    }
}