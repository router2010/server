using System.Collections.Generic; 
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.ContactInfo
{
    public interface IContactInfoRepository
    {
        IEnumerable<CONTACTINFO> All();
        CONTACTINFO Find(int id);
        CONTACTINFO Find(int objectId, int objectType);
        void Add(CONTACTINFO entity);
        void Remove(int id);
        void Remove(CONTACTINFO entity);
        void Update(CONTACTINFO entity);
    }
}