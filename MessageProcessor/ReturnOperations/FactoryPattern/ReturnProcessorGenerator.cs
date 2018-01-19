using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern
{
    public class ReturnProcessorGenerator
    {
        public static IReturnProcessor GetReturnProcessorGenerator(OperationsCode operationCode)
        {
            IReturnProcessor returnProcessor = null;

            if (operationCode == OperationsCode.PP_PURCHASE)
                returnProcessor = new PurchaseReturnProcessor();
            else if (operationCode == OperationsCode.PP_CARD_LOAD)
                returnProcessor = new CardLoadReturnProcessor();
            else if (operationCode == OperationsCode.PP_ACTIVATION)
                returnProcessor = new CardActivationReturnProcessor();

            return returnProcessor;
        }
    }
}