using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Acquirer
{
    public interface IAcquirerRepository
    {
        IEnumerable<ACQUIRER> All();
        ACQUIRER Find(int id);
        IEnumerable<ACQUIRER> GetAcquirerInTerminalAcquirerMapByTerminalId(int terminalId);
        void Add(ACQUIRER entity);
        void Remove(int id);
        void Remove(ACQUIRER entity);
        void Update(ACQUIRER entity);
    }
}