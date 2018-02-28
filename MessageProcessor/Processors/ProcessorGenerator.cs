using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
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
                    processor = new NetworkProcessor();
                    break;
            }
            return processor;
        }
    }
}