using System;
using Verisoft.CardixNET.TMS.Config;

namespace Verisoft.CardixNET.TMS.Processors
{
    public interface IProcessor : IDisposable
    {
        byte[] Process(IsoMsgContainer isoMessageContainer);
    }
}