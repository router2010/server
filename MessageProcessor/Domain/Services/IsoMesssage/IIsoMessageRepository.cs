using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage
{
    public interface IIsoMessageRepository
    {
        IEnumerable<ISO_MESSAGE> All();
        ISO_MESSAGE Find(int id);
        void Add(ISO_MESSAGE entity);
        void Remove(int id);
        void Remove(ISO_MESSAGE entity);
        void Update(ISO_MESSAGE entity);
        void Insert(string query);
    }
}