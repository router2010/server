using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service
{
    public class MessageListenerTest : IDisposable
    {
        public byte[] MessageHandler(IsoMsgContainer requestIsoMsgContainer)
        {
            byte[] requestMessage = { };
            byte[] responseMessage = { };

            try
            {
                requestMessage = MessageParser.ParseSendMessageTEST(ref requestIsoMsgContainer);
            }
            catch (System.Exception)
            {
                MtiStruct mtiStructError = new MtiStruct();
                string errorCode = "25"; //ResponseCodes.UnableToLocate;
                string errorMessage = "Parser Error";
                byte[] returnErrorMessage;

                long tempLong;
                byte tempByte = (byte)Math.DivRem(requestMessage[0], 16, out tempLong);
                mtiStructError.Version = (IsoVersion)tempByte;
                mtiStructError.Class = (IsoClass)tempLong;
                tempByte = (byte)Math.DivRem(requestMessage[1], 16, out tempLong);
                mtiStructError.Function = (IsoFunction)tempByte;
                returnErrorMessage = MessageParserHelper.GetParserSimpleResponseMessage(mtiStructError, errorCode, errorMessage, false);
                WriteResponseMessage(returnErrorMessage);
            }

            if (requestIsoMsgContainer.Mti.Origin != IsoOrigin.Acquirer && requestIsoMsgContainer.Mti.Origin != IsoOrigin.AcquirerRepeat)
            {
                WriteResponseMessage(GetInvalidTransactionResponse(requestMessage));
            }

            using (IProcessor processor = ProcessorGenerator.GetProcessor(requestIsoMsgContainer.Mti))
            {
                if (processor == null)
                    throw new System.Exception("Unsupport MTI");

                responseMessage = processor.Process(requestIsoMsgContainer);
            }

            return responseMessage;
        }

        private byte[] GetInvalidTransactionResponse(byte[] readBuffer)
        {
            MtiStruct mti = new MtiStruct();
            string responseCode = "12"; //ResponseCodes.InvalidTransaction;
            string resMsg = "ERR";

            long tempLong;
            byte tempByte = (byte)Math.DivRem(readBuffer[0], 16, out tempLong);
            mti.Version = (IsoVersion)tempByte;
            mti.Class = (IsoClass)tempLong;
            tempByte = (byte)Math.DivRem(readBuffer[1], 16, out tempLong);
            mti.Function = (IsoFunction)tempByte;

            return MessageParserHelper.GetParserSimpleResponseMessage(mti, responseCode, resMsg, false);
        }

        private void WriteResponseMessage(byte[] responseMessage)
        {
            byte[] variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(responseMessage.Length.ToString("X4"), false); //MessageParserHelper.HexStr2ByteArray(responseMessage.Length.ToString().PadLeft(4, '0'));

            byte[] responseByteArray = new byte[responseMessage.Length + 2];
            Array.Copy(variableFieldMsgLength, responseByteArray, variableFieldMsgLength.Length);
            Array.Copy(responseMessage, 0, responseByteArray, variableFieldMsgLength.Length, responseMessage.Length);

            //OutboundQueueSender.PutMessage(responseByteArray);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}