using System;
using System.Globalization;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class StarId : IDisposable
    {
        public StarId(string inputValue)
        {
       
            //byte termId = 0x80;
            //byte issuerId = 0x40;
            //byte acquierId = 0x20;
            //byte processorId = 0x10;
            int offset = 0;

            Message = inputValue;

            //byte byteMap = MessageParserHelper.HexStr2ByteArray(inputValue.Substring(offset, 2))[0];
            byte byteMap = byte.Parse(inputValue.Substring(0, 1), NumberStyles.AllowHexSpecifier);
            byte byteMap2 = byte.Parse(inputValue.Substring(1, 1), NumberStyles.AllowHexSpecifier);

            offset += 2;

            if ((byteMap & 1) == 1)
            {
                ProcessorId = inputValue.Substring(offset, 6);
                offset += 6;
            }

            if ((byteMap & 2) == 2)
            {
                AcquirerNetworkId = inputValue.Substring(offset, 3);
                offset += 3;
            }

            if ((byteMap & 4) == 4)
            {
                IssuerNetworkId = inputValue.Substring(offset, 3);
                offset += 3;
            }

            if ((byteMap & 8) == 8)
            {
                PseudoTerminalId = inputValue.Substring(offset, 6);
                offset += 6;
            }

            if ((byteMap2 & 8) == 8)
            {
                AuthTimeout = inputValue.Substring(offset, 2);
                offset += 2;
            }

            if ((byteMap2 & 4) == 4)
            {
                OpenAccount = inputValue.Substring(offset, 15);
                offset += 15;
            }

            if ((byteMap2 & 2) == 2)
            {
                ProcessingFlags = inputValue.Substring(offset, 5);
            }
        }

        public string PseudoTerminalId { get; set; }
   
        public string IssuerNetworkId { get; set; }

        public string AcquirerNetworkId { get; set; }

        public string ProcessorId { get; set; }

        public string ProcessingFlags { get; set; }

        public string AuthTimeout { get; set; }

        public string OpenAccount { get; set; }

        public string Message { get; set; }

        public override string ToString()
        {
            return Message;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}