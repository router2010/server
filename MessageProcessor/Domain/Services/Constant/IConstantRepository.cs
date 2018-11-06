using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Constant
{
    public interface IConstantRepository
    {
        IEnumerable<CONSTANT> All();
        CONSTANT Find(int id);
        IEnumerable<CONSTANT> Find(string constantName);
        void Add(CONSTANT entity);
        void Remove(int id);
        void Remove(CONSTANT entity);
        void Update(CONSTANT entity);
    }
}