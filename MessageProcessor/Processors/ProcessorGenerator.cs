using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.NetworkProcessors;


namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors
{
    public class ProcessorGenerator
    {
        public static IProcessor GetProcessor(MtiStruct mtiStruct)
        {
            IProcessor processor = null;

            switch (mtiStruct.Class)
            {
                case IsoClass.Network:
                    processor = new NetworkProcessor();
                    break;
            }
            return processor;
        }
    }
}