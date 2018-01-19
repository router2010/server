using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model
{
    public class CardTransferModel
    {
        public CardTransferModel()
        {
            CardTransfer = new CARD_TRANSFER();
            Card = new CARD();
            Financialinfo = new FINANCIALINFO();
        }

        public CARD_TRANSFER CardTransfer { get; set; }
        public CARD Card { get; set; }
        public FINANCIALINFO Financialinfo { get; set; }
    }
}