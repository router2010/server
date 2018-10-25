using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.TableVersions
{
    public interface ITableVersionsRepository
    {
        IEnumerable<TABLE_VERSIONS> All();
        TABLE_VERSIONS Find(int id);
        TABLE_VERSIONS FindByTableType(int tableType);
       
    }
}