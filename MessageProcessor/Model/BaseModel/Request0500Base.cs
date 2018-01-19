using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.BaseModel
{
    public abstract class Request0500Base
    {
        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }
        
        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }

        /// <summary>
        /// do not return back to Acquirer
        /// </summary>
        [PropertyField(Seq = 42, MinLength = 15, MaxLength = 15, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Conditional, DatabaseColumnName = "MERCHANT_ID")]
        public string MerchantId { get; set; }

        /// <summary>
        /// Positions 1-23 Address
        /// Positions 24-36 City
        /// Positions 37-38 State
        /// Positions 39-40 Country
        /// </summary>
        [PropertyField(Seq = 43, MinLength = 40, MaxLength = 40, FieldType = FieldFormat.AlphaNumericSpecial, Condition = PropertyCondition.Mandatory, Format = FieldStringFormat.MerchantLocation)]
        public MerchantLocation MerchantLocation { get; set; } 
        
        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = FieldFormat.AlphaNumericSpecial)]
        public AdditionalPrivateData AdditionalPrivateData { get; set; }
    }
}