using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.BaseModel
{
    public abstract class Response0510Base
    {
        [PropertyField(Seq = 3, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "PROCESSING_CODE")]
        public string ProcessingCode { get; set; }
        
        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = FieldFormat.Numeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        /// <summary>
        /// A code that defines the disposition of a message.
        /// </summary>
        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory)]
        public string ResponseCode { get; set; }

        [PropertyField(Seq = 41, MinLength = 8, MaxLength = 8, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory, DatabaseColumnName = "TERMINAL_ID")]
        public string TerminalId { get; set; }
    }
}