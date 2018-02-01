using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IResponseCodesRepository ResponseCodesRepository { get; }

        INetworkMessageRepository NetworkMessageRepository { get; }

        void Commit();
    }
}