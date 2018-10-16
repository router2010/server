using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities; 

namespace Verisoft.CardixNET.TMS.Domain.Services.Terminal
{
    public interface ITerminalRepository
    {
        IEnumerable<TERMINAL> All();
        TERMINAL Find(int id);
        TERMINAL GetTerminalByTerminalCodeAndSerialNo(string terminalCode, string serialNo);
        TERMINAL GetTerminalBySerialNo(string serialNo);
        void Add(TERMINAL entity);
        void Remove(int id);
        void Remove(TERMINAL entity);
        void Update(TERMINAL entity);
    }
}