using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern.Model
{
    public class ReturnModel
    {
        public CARD Card { get; set; }
        public FINANCIALINFO Financialinfo { get; set; }
        public AUTHORIZATION_EXTRA AuthorizationExtra { get; set; }
        public CARD_STATUS_LOG CardStatusLog { get; set; }
    }
}