using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.CardNet;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern
{
    public class ProcessorGenerator
    {
        public static IGenerateProcessor GetProcessor(short operationCode)
        {
            IGenerateProcessor generateProcessor = null;

            #region OLD OPERATIONS
            //if (operationCode == (short)OperationsCode.PP_PRE_AUTHORIZATION)
            //{
            //    generateProcessor = new PreAuthorizationProcessor();
            //    return generateProcessor;
            //}

            //if (operationCode == (short)OperationsCode.PP_PRE_AUTHORIZATION_ADVICE)
            //{
            //    generateProcessor = new PreAuthorizationAdviceProcessor();
            //    return generateProcessor;
            //}

            //if (operationCode == (short)OperationsCode.PP_CASH_WITHDRAWAL)
            //{
            //    generateProcessor = new CashWithdrawalProcessor();
            //    return generateProcessor;
            //}

            //if (operationCode == (short)OperationsCode.PP_PAYMENT)
            //{
            //    generateProcessor = new PaymentProcessor();
            //    return generateProcessor;
            //}

            //if (operationCode == (short)OperationsCode.PP_PRE_AUTHORIZATION_COMPLETION)
            //{
            //    generateProcessor = new PreAuthorizationCompletionProcessor();
            //    return generateProcessor;
            //}

            //if (operationCode == (short)OperationsCode.PP_PIN_CHANGE)
            //{
            //    generateProcessor = new PinChangeProcessor();
            //    return generateProcessor;
            //}
            #endregion

            if (operationCode == (short)OperationsCode.BATCH_SETTLEMENT)
            {
                generateProcessor = new BatchSettlementProcessor();
                return generateProcessor;
            }

            //if (operationCode == (short)OperationsCode.BATCH_UPLOAD)
            //{
            //    generateProcessor = new CardActivationProcessor();
            //    return generateProcessor;
            //}

            return null;
        }
    }
}