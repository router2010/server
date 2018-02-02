using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.AdministrativeModel;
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
                WriteRequestInfo(true, requestIsoMsgContainer);
                WriteRequestMessage(requestMessage);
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
                return Prepare620Message(requestIsoMsgContainer);
            }

         //   if (requestIsoMsgContainer.Mti.Origin != IsoOrigin.Acquirer && requestIsoMsgContainer.Mti.Origin != IsoOrigin.AcquirerRepeat)
         if(requestIsoMsgContainer.Subheader.MTI != "0800")
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Invalid MTI:{0}", requestIsoMsgContainer.Subheader.MTI)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid MTI:{0}", requestIsoMsgContainer.Subheader.MTI));
                return Prepare620Message(requestIsoMsgContainer);
            }

            try
            {
                using (IProcessor processor = ProcessorGenerator.GetProcessor(requestIsoMsgContainer.Mti))
                {
                    if (processor == null)
                    {
                        return Prepare620Message(requestIsoMsgContainer);
                    }
                    responseMessage = processor.Process(requestIsoMsgContainer);
                }

                if (responseMessage == null)
                {
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Invalid MTI");
                    return Prepare620Message(requestIsoMsgContainer);
                }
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
                return Prepare620Message(requestIsoMsgContainer);
            }
            var responseIsoMsgContainer = MessageParser.ParseReceiveMessage(responseMessage);
            WriteResponseInfo(true, responseIsoMsgContainer);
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

        private static void WriteRequestInfo(bool debugStatus, IsoMsgContainer requestIsoMsgContainer)
        {
            if (requestIsoMsgContainer.Fields == null)
                return;
            try
            {
                var field03 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 3);
                var field11 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);
                var field22 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 22);
                var field37 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 37);
                var field38 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 38);




                Console.WriteLine("REQUEST MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, POS Entry Mode = {3}, RRN(F-37) = {4}, Auth. Code(F-38) = {5}]", requestIsoMsgContainer.Subheader.MTI, field03.Value, field11.Value, field22.Value, field37.Value, field38.Value);
            }
            catch (System.Exception)
            {
                return;
            }
        }

        private static void WriteResponseInfo(bool debugStatus, IsoMsgContainer requestIsoMsgContainer)
        {
            if (requestIsoMsgContainer.Fields == null)
                return;

            try
            {
                var field03 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 3);
                var field11 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);
                var field22 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 22);
                var field37 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 37);
                var field38 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 38);
                var field39 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 39);
                Console.WriteLine("RESPONSE MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, POS Entry Mode = {3}, RRN(F-37) = {4}, Auth. Code(F-38) = {5}, Response Code = {6}]", requestIsoMsgContainer.Mti, field03.Value, field11.Value, field22.Value, field37.Value, field38.Value, field39.Value);
            }
            catch (System.Exception)
            {
                return;
            }
        }

        private void WriteRequestMessage(byte[] requestMessage)
        {
            byte[] variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(requestMessage.Length.ToString("X4"), false); //MessageParserHelper.HexStr2ByteArray(responseMessage.Length.ToString().PadLeft(4, '0'));

            byte[] requestByteArray = new byte[requestMessage.Length + 2];
            Array.Copy(variableFieldMsgLength, requestByteArray, variableFieldMsgLength.Length);
            Array.Copy(requestMessage, 0, requestByteArray, variableFieldMsgLength.Length, requestMessage.Length);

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

        private byte[] Prepare620Message(IsoMsgContainer isoMsgContainer)
        {
            AdministrativeMessageResponse administrativeMessageResponse = new AdministrativeMessageResponse
            {
                TransactionDate = DateTime.UtcNow,
                NetworkManagementInformationCode = 900,
                AdditionalPrivateData = "Error"
            };
            isoMsgContainer.Mti.Class = IsoClass.Administrative;
            isoMsgContainer.Mti.Function = IsoFunction.RequestResponse;
            if (isoMsgContainer.Fields == null)
                isoMsgContainer.Fields = new List<Iso8583Field>();
            else
            {
                Iso8583Field stan = isoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);
                administrativeMessageResponse.Stan = stan.Value as string;
            }

            return MessageParser.ParseSendMessage(administrativeMessageResponse, ref isoMsgContainer);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}