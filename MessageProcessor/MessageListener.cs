using System;
using System.Linq;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Model;
using Verisoft.CardixNET.TMS.Processors;
using Verisoft.CardixNET.TMS.Processors.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS
{
    public class MessageListener : IDisposable
    {
        public byte[] MessageHandler(byte[] requestMessage)
        {
            ProcessorModel processorModel = new ProcessorModel();
            IsoMsgContainer requestIsoMsgContainer = new IsoMsgContainer();
            try
            {
                requestIsoMsgContainer = MessageParser.ParseReceiveMessage(requestMessage);
                WriteRequestInfo(requestIsoMsgContainer);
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
            }
            try
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    unitOfWork.IsoMessageRepository.Add(new ISO_MESSAGE
                    {
                        MESSAGE = requestIsoMsgContainer.RequestHexMessage,
                        INSERTDATE = DateTime.Now
                    });
                    unitOfWork.Commit();
                }

                using (IProcessor processor = ProcessorGenerator.GetProcessor(requestIsoMsgContainer.Mti))
                {
                    if (processor == null)
                    {
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Invalid MTI");
                        return null; // default bir mesaj gönderilecek.
                    }
                    processorModel = processor.Process(requestIsoMsgContainer);

                    using (UnitOfWork unitOfWork = new UnitOfWork())
                    {
                        unitOfWork.IsoMessageRepository.Add(new ISO_MESSAGE
                        {
                            MESSAGE = requestIsoMsgContainer.ResponseHexMessage,
                            INSERTDATE = DateTime.Now
                        });
                        unitOfWork.Commit();
                    }
                }

                if (processorModel == null)
                {
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Invalid MTI");
                    return null; // default bir mesaj gönderilecek.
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

                return null; // default bir mesaj gönderilecek.
            }

            WriteResponseInfo(processorModel.ResponseMTI, processorModel.ResponseModel);

            return AddMessageLengthToResponseMessage(processorModel.ResponseData);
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

                Console.WriteLine("REQUEST MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}]", requestIsoMsgContainer.Mti, field03.Value, field11.Value);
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

        private static void WriteResponseInfo(string MTI, ResponseModel responseModel)
        {
            try
            {
                Console.WriteLine("RESPONSE MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, RRN(F-37) = {3}, Response Code(F-39) = {4}]", MTI, responseModel.ProcessingCode, responseModel.Stan, responseModel.RetRefNo, responseModel.ResponseCode);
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
         
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}