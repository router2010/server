using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Email
{
    public interface IEmailRepository
    {
        IEnumerable<EMAIL> All();
        EMAIL Find(long id);
        void Add(EMAIL entity);
        void Remove(long id);
        void Remove(EMAIL entity);
        void Update(EMAIL entity);
    }
}