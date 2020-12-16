using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage.Model;

namespace Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage
{
    public interface IIsoMessageRepository
    {
        IEnumerable<ISO_MESSAGE> All();
        ISO_MESSAGE Find(long id);
        long Add(ISO_MESSAGE entity);
        void Remove(long id);
        void Remove(ISO_MESSAGE entity);
        void Update(ISO_MESSAGE entity);
        void Insert(string query);
        List<TransactionDetailModel> TransactionDetails(string serialNo, string BatchTrackId);
    }
}