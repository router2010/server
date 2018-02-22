using System;
using System.Runtime.Serialization;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper.TLV;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model
{
    public class ResponseModel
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

        /// <summary>
        /// Position 1-4 Julian date (YDDD), For example: January 15, 2006 = 6015 / Position 5-12 Actual terminal sequence number.
        /// </summary>
        [PropertyField(Seq = 37, MinLength = 12, MaxLength = 12, FieldType = Enums.FieldFormat.AlphaNumeric, DatabaseColumnName = "RET_REFNO")]
        public string PosRefno { get; set; }

        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = Enums.FieldFormat.AlphaNumeric)]
        public string ResponseCode { get; set; }

        [PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Format = Enums.FieldStringFormat.MerchantLocation)]
        public DeviceDetail DeviceDetail { get; set; }

        [PropertyField(Seq = 62, MinLength = 0, MaxLength = 12, FieldType = Enums.FieldFormat.AlphaNumericSpecial)]
        public byte[] PackageData { get; set; }

        //[PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = Enums.FieldFormat.AlphaNumericSpecial)]
        //[IgnoreDataMember]
        //public TLV AdditionalPrivateData { get; set; }
    }
}