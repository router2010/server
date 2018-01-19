using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation;


namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors
{
    public class ProcessorGenerator
    {
        public static IProcessor GetProcessor(MtiStruct mtiStruct)
        {
            IProcessor processor = null;

            switch (mtiStruct.Class)
            {
                case IsoClass.Authorization:
                case IsoClass.Financial:
                case IsoClass.Reversal:
                    processor = new MainProcessor();
                    break;
                case IsoClass.Reconciliation:
                    processor = new ReconciliationProcessor();
                    break;
                    //case IsoClass.Network:
                    //    processor = new NetworkProcessor();
                    //    break;
            }
            return processor;
        }
    }
}