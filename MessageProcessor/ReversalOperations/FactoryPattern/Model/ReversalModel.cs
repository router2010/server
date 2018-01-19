using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model
{
    public class ReversalModel
    {
        public CARD Card { get; set; }
        public FINANCIALINFO Financialinfo { get; set; }

        public CARD_STATUS_LOG CardStatusLog { get; set; }
    }
}