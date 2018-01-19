using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors
{
    public interface IProcessor : IDisposable
    {
        byte[] Process(IsoMsgContainer isoMessageContainer);
    }
}