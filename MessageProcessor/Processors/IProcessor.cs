using System;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Processors.Model;

namespace Verisoft.CardixNET.TMS.Processors
{
    public interface IProcessor : IDisposable
    {
        ProcessorModel Process(IsoMsgContainer isoMessageContainer);
    }
}