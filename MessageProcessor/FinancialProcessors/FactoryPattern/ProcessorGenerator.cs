using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern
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

            if (operationCode == (short)OperationsCode.PP_CARD_LOAD)
            {
                generateProcessor = new CardLoadProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_ACTIVATION)
            {
                generateProcessor = new CardActivationProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_PURCHASE)
            {
                generateProcessor = new PurchaseProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_QUASI_CASH)
            {
                generateProcessor = new PurchaseProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_RETURN)
            {
                generateProcessor = new ReturnProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_INQUIRY)
            {
                generateProcessor = new InquiryProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_INQUIRYWITHPIN)
            {
                generateProcessor = new InquiryProcessor();
                return generateProcessor;
            }

            if (operationCode == (short)OperationsCode.PP_REVERSAL)
            {
                generateProcessor = new ReversalProcessor();
                return generateProcessor;
            }

            return null;
        }
    }
}