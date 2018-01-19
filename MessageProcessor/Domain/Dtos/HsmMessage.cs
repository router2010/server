using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class HsmMessage : IDisposable
    {
        public byte[] ReturnBytes { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}