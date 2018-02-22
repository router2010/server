using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseData
{
    public interface IResponseDataRepository
    {
        IEnumerable<RESPONSE_DATA> All();
        RESPONSE_DATA Find(int id);
        IEnumerable<RESPONSE_DATA> GetResponseDataByTerminalId(int terminalId);
        void Add(RESPONSE_DATA entity);
        void Remove(int id);
        void Remove(RESPONSE_DATA entity);
        void Update(RESPONSE_DATA entity);
    }
}