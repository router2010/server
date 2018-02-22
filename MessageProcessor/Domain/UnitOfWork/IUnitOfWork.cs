using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseData;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.Terminal;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IResponseCodesRepository ResponseCodesRepository { get; }

        INetworkMessageRepository NetworkMessageRepository { get; }

        ITerminalRepository TerminalRepository { get; }

        IResponseDataRepository ResponseDataRepository { get; }

        void Commit();
    }
}