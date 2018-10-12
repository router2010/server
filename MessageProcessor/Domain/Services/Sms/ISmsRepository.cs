using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Sms
{
    public interface ISmsRepository
    {
        IEnumerable<SMS> All();
        SMS Find(int id);
        void Add(SMS entity);
        void Remove(int id);
        void Remove(SMS entity);
        void Update(SMS entity);
    }
}