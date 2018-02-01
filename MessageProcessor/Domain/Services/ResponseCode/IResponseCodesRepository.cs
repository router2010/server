using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode
{
    public interface IResponseCodesRepository
    {
        IEnumerable<RESPONSE_CODES> All();
        RESPONSE_CODES Find(int id);
        RESPONSE_CODES GetResponseCodeByInternalResponseCode(string internalResponseCode);
        void Add(RESPONSE_CODES entity);
        void Remove(int id);
        void Remove(RESPONSE_CODES entity);
        void Update(RESPONSE_CODES entity);
    } 
}