using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Currency
{
    public interface ICurrencyRepository
    {
        IEnumerable<CURRENCY> All();
        CURRENCY Find(string currencyCode);
        CURRENCY Find(int id);
        void Add(CURRENCY entity);
        void Remove(int id);
        void Remove(CURRENCY entity);
        void Update(CURRENCY entity);
    }
}