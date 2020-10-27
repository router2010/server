using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.FinancialProcessors;
using Verisoft.CardixNET.TMS.GeneralProcessors;
using Verisoft.CardixNET.TMS.NetworkProcessors;

namespace Verisoft.CardixNET.TMS.Processors
{
    public static class ProcessorGenerator
    {
        public static IProcessor GetProcessor(MtiStruct mtiStruct)
        {
            IProcessor processor = null;

            switch (mtiStruct.Class)
            {
                case Enums.IsoClass.Network:
                case Enums.IsoClass.Reconciliation:
                    processor = new NetworkProcessor();
                    break;
                case Enums.IsoClass.Financial:
                    processor = new FinancialProcessor();
                    break;
                default:
                    processor = new GeneralProcessor();
                    break;
            }
            return processor;
        }
    }
}