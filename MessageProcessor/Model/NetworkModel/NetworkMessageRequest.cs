using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.NetworkModel
{
    public class NetworkMessageRequest : NetworkMessageBase
    {
        /// <summary>
        /// Message security code.
        /// </summary>
        [PropertyField(Seq = 96, MinLength = 8, MaxLength = 8, FieldType = Enums.FieldFormat.AlphaNumeric, DatabaseColumnName = "MESSAGE_SECURITY_CODE")]
        public string MessageSecurityCode { get; set; }
    }
}