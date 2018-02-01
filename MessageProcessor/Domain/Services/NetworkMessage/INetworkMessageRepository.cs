using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage
{
    public interface INetworkMessageRepository
    {
        IEnumerable<NETWORK_MESSAGES> All();
        NETWORK_MESSAGES Find(int id);
        void Add(NETWORK_MESSAGES entity);
        void Remove(int id);
        void Remove(NETWORK_MESSAGES entity);
        void Update(NETWORK_MESSAGES entity);
    }
}