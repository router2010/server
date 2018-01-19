using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception
{
    public class MessageParsingException : System.Exception, IDisposable
    {
        public MessageParsingException(string msg)
            : base(msg)
        {

        }

        public MessageParsingException(string msg, System.Exception innerException)
            : base(msg, innerException)
        {
            
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}