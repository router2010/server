using System;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service
{
    public class MessageListener : IDisposable
    {
        public byte[] MessageHandler(byte[] requestMessage)
        {
            byte[] responseMessage = null;
            IsoMsgContainer requestIsoMsgContainer;
            try
            {
                requestIsoMsgContainer = MessageParser.ParseReceiveMessage(requestMessage);
                WriteRequestInfo(requestIsoMsgContainer);
                // WriteRequestMessage(requestMessage);
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Message Parsing Error:{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Requested ISO Message can not parsed. Message:{0}, Error:{1}", MessageParserHelper.ByteArrayToHexString(requestMessage, false), ex));
                requestIsoMsgContainer = new IsoMsgContainer();
                //return Prepare620Message(requestIsoMsgContainer);
            }
            try
            {
                using (IProcessor processor = ProcessorGenerator.GetProcessor(requestIsoMsgContainer.Mti))
                {
                    if (processor == null)
                    {
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Invalid MTI");
                        return responseMessage; // default bir mesaj gönderilecek.
                    }
                    responseMessage = processor.Process(requestIsoMsgContainer);
                }

                if (responseMessage == null)
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Invalid MTI");
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Message Can not Sent:{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Message Can not Sent:{0}", ex));
                // default bir mesaj gönderilecek.
            }
            //var responseIsoMsgContainer = MessageParser.ParseReceiveMessage(responseMessage);
            //WriteResponseInfo(responseIsoMsgContainer);

            //WriteResponseMessage(responseMessage);

            return AddMessageLengthToResponseMessage(responseMessage);
        }

        private byte[] AddMessageLengthToResponseMessage(byte[] responseMessage)
        {
            try
            {
                byte[] variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(responseMessage.Length.ToString("X4"), false);
                byte[] responseByteArray = new byte[responseMessage.Length + 2];
                Array.Copy(variableFieldMsgLength, responseByteArray, variableFieldMsgLength.Length);
                Array.Copy(responseMessage, 0, responseByteArray, variableFieldMsgLength.Length, responseMessage.Length);

                return responseByteArray;
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Message Lenght can not add to response message:{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Message Lenght can not add to response message:{0}", ex));
            }
            return null;
        }

        private static void WriteRequestInfo(IsoMsgContainer requestIsoMsgContainer)
        {
            if (requestIsoMsgContainer.Fields == null)
                return;
            try
            {
                var field03 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 3);
                var field11 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);
                var field12 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 12);
                var field13 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 13);

                Console.WriteLine("REQUEST MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, Time(F-12) = {3}, Date(F-13) = {4}]", requestIsoMsgContainer.Mti, field03.Value, field11.Value, field12.Value, field13.Value);
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Request Message can not write on screen :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Request Message can not write on screen :{0}", ex));
            }
        }

        private static void WriteResponseInfo(IsoMsgContainer requestIsoMsgContainer)
        {
            if (requestIsoMsgContainer.Fields == null)
                return;

            try
            {
                var field03 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 3);
                var field11 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);
                var field12 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 12);
                var field13 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 13);

                Console.WriteLine("RESPONSE MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, Time(F-12) = {3}, Date(F-13) = {4}]", requestIsoMsgContainer.Mti, field03.Value, field11.Value, field12.Value, field13.Value);
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Response Message can not write on screen :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Response Message can not write on screen :{0}", ex));
            }
        }

        private void WriteRequestMessage(byte[] requestMessage)
        {
            #region Neden var olduğu anlaşılamadı??
            //byte[] variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(requestMessage.Length.ToString("X4"), false); //MessageParserHelper.HexStr2ByteArray(responseMessage.Length.ToString().PadLeft(4, '0'));

            //byte[] requestByteArray = new byte[requestMessage.Length + 2];
            //Array.Copy(variableFieldMsgLength, requestByteArray, variableFieldMsgLength.Length);
            //Array.Copy(requestMessage, 0, requestByteArray, variableFieldMsgLength.Length, requestMessage.Length);

            #endregion

            try
            {
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Request Message is Successfully get from Inbound:{0}", MessageParserHelper.ByteArrayToHexString(requestMessage, false)));
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Request Message can not get from Inbound :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Request Message can not get from Inbound :{0}", ex));
            }
        }

        private void WriteResponseMessage(byte[] requestMessage)
        {
            try
            {
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Response Message is Successfully sent to client:{0}", MessageParserHelper.ByteArrayToHexString(requestMessage, false)));
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Response Message can not Successfully sent to client :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Response Message can not Successfully sent to client :{0}", ex));
            }
        }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}