using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.NetworkModel
{
    public class NetworkMessageResponse : NetworkMessageBase
    {
        [PropertyField(Seq = 39, MinLength = 2, MaxLength = 2, FieldType = Enums.FieldFormat.AlphaNumeric, Condition = Enums.PropertyCondition.Mandatory)]
        public string ResponseCode { get; set; }
    }
}