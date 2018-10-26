using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.TerminalAcquirerMap
{
    public interface ITerminalAcquirerMapRepository
    {
        IEnumerable<TERMINAL_ACQUIRER_MAP> All();
        TERMINAL_ACQUIRER_MAP Find(int id);
        IEnumerable<TERMINAL_ACQUIRER_MAP> GetTerminalAcquirerMapByTerminalIdAndStatus(int terminalId, int status);
        void Add(TERMINAL_ACQUIRER_MAP entity);
        void Remove(int id);
        void Remove(TERMINAL_ACQUIRER_MAP entity);
        void Update(TERMINAL_ACQUIRER_MAP entity);
    }
}
