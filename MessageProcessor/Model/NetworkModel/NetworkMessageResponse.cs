using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model.NetworkModel
{
    public class NetworkMessageResponse : NetworkMessageBase
    {
        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = FieldFormat.AlphaNumeric, Condition = PropertyCondition.Mandatory)]
        public string ResponseCode { get; set; }
    }
}