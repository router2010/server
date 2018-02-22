using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.Terminal
{
    public interface ITerminalRepository
    {
        IEnumerable<TERMINAL> All();
        TERMINAL Find(int id);
        TERMINAL GetTerminalBySerialNo(string serialNo);
        void Add(TERMINAL entity);
        void Remove(int id);
        void Remove(TERMINAL entity);
        void Update(TERMINAL entity);
    }
}