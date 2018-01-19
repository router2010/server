using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model
{
    public class ProcessorModel
    {
        public CARD Card { get; set; }
        public FINANCIALINFO Financialinfo { get; set; }
        public AUTHORIZATION_MONET AuthorizationMonet { get; set; }
        public CARD_STATUS_LOG CardStatusLog { get; set; }
        public CardTransferModel CardTransferModel { get; set; }
        public object ResponseObject { get; set; }
        public ValidationErrorModel ValidationErrorModel { get; set; }
    }

    public class CardTransferModel
    {
        public CARD Card { get; set; }
        public FINANCIALINFO Financialinfo { get; set; }
        public IList<AUTHORIZATION> AuthorizationList { get; set; }
        public CARD_TRANSFER CardTransfer { get; set; }
    }
}