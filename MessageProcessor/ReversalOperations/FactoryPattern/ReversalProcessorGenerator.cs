using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern
{
    public class ReversalProcessorGenerator
    {
        public static IReversalProcessor GetReversalProcessorGenerator(OperationsCode operationCode)
        {
            IReversalProcessor reversalProcessor = null;

            if (operationCode == OperationsCode.PP_ACTIVATION)
                reversalProcessor = new CardActivationReversalProcessor();

            else if (operationCode == OperationsCode.PP_CARD_LOAD)
                reversalProcessor = new CardLoadReversalProcessor();

            else if (operationCode == OperationsCode.PP_PURCHASE)
                reversalProcessor = new PurchaseReversalProcessor();

            else if (operationCode == OperationsCode.PP_RETURN)
                reversalProcessor = new ReturnReversalProcessor();

            //else if (operationCode == OperationsCode.PP_CASH_WITHDRAWAL)
            //    reversalProcessor = new CashWithDrawalReversalProcessor();

            //else if (operationCode == OperationsCode.PP_PAYMENT)
            //    reversalProcessor = new PaymentReversalProcessor();

            //else if (operationCode == OperationsCode.PP_PRE_AUTHORIZATION)
            //    reversalProcessor = new PreAuthorizationReversalProcessor();

            //else if (operationCode == OperationsCode.PP_PRE_AUTHORIZATION_COMPLETION)
            //    reversalProcessor = new PreAuthorizationCompletionReversalProcessor();

            return reversalProcessor;
        }
    }
}