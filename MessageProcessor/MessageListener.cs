using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Helper.TLV;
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
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Requested ISO Message can not parsed. Message:{0}, Error:{1}", MessageParse.Helper.ByteArrayToHexString(requestMessage, false), ex));
            }
            try
            {
                if (!string.IsNullOrEmpty(requestIsoMsgContainer.RequestHexMessage))
                {
                    long InsertedId=0;

                    using (UnitOfWork unitOfWork = new UnitOfWork())
                    {

                        InsertedId = unitOfWork.IsoMessageRepository.Add(new ISO_MESSAGE
                        {
                            MESSAGE = requestIsoMsgContainer.RequestHexMessage,
                            INSERTDATE = DateTime.Now
                        });
                        unitOfWork.Commit();
                    }

                    InsertISODetail(requestIsoMsgContainer, InsertedId);

                }

                using (IProcessor processor = ProcessorGenerator.GetProcessor(requestIsoMsgContainer.Mti))
                {
                    if (processor == null)
                    {
                        Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, "Invalid MTI");
                        return null; // default bir mesaj gönderilecek.
                    }
                    processorModel = processor.Process(requestIsoMsgContainer);

                    if (!string.IsNullOrEmpty(requestIsoMsgContainer.ResponseHexMessage))
                    {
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
                }

                if (processorModel == null)
                {
                    Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, "Invalid MTI");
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
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Message Can not Sent:{0}", ex));

                return null; // default bir mesaj gönderilecek.
            }

            WriteResponseInfo(processorModel.ResponseMTI, processorModel.ResponseModel);

            return AddMessageLengthToResponseMessage(processorModel.ResponseData);
        }

        private byte[] AddMessageLengthToResponseMessage(byte[] responseMessage)
        {
            try
            {
                byte[] variableFieldMsgLength = MessageParse.Helper.HexStringToByteArray(responseMessage.Length.ToString("X4"), false);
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
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Message Lenght can not add to response message:{0}", ex));
            }
            return null;
        }
        static void TimerStatisticHanlder()
        {
            return;
            var totalMemoryMb = Math.Round((double)GC.GetTotalMemory(false) / 1024 / 1024);
            // Calculate memory delta
            // Print out statistics
           // Console.WriteLine("Time : {0} - Used memory: {1} Mbytes, ", DateTime.Now.ToString("HH:mm:ss"),totalMemoryMb);
            // Store total memory for delta calculation
        
        }
        private static void WriteRequestInfo(IsoMsgContainer requestIsoMsgContainer)
        {
            if (requestIsoMsgContainer.Fields == null)
                return;
            try
            {
                var field03 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 3);
                var field11 = requestIsoMsgContainer.Fields.FirstOrDefault(r => r.Number == 11);

               // Console.WriteLine("REQUEST MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}]", requestIsoMsgContainer.Mti, field03.Value, field11.Value);
                TimerStatisticHanlder();
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Request Message can not write on screen :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Request Message can not write on screen :{0}", ex));
            }
        }

        private static void WriteResponseInfo(string MTI, ResponseModel responseModel)
        {
            try
            {
                //Console.WriteLine("RESPONSE MTI = {0} [Fields : Proc. Code = {1}, Stan(F-11) = {2}, RRN(F-37) = {3}, Response Code(F-39) = {4}]", MTI, responseModel.ProcessingCode, responseModel.Stan, responseModel.RetRefNo, responseModel.ResponseCode);
                TimerStatisticHanlder();
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Response Message can not write on screen :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Response Message can not write on screen :{0}", ex));
            }
        }

        private void WriteRequestMessage(byte[] requestMessage)
        {
            try
            {
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Request Message is Successfully get from Inbound:{0}", MessageParse.Helper.ByteArrayToHexString(requestMessage, false)));
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Request Message can not get from Inbound :{0}", ex)
                });
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Request Message can not get from Inbound :{0}", ex));
            }
        }

        private void ParseAndInsertField63(byte[] FieldValue, long IsoMessageID)
        {
            try
            {
                if (FieldValue == null || FieldValue.Count() <= 0) return;

                TLV additionalPrivateData = new TLV();
                additionalPrivateData.ParseTlv(FieldValue);

                foreach (var obj in additionalPrivateData.ObjectList)
                {
                    string FormattedString = null;
                    string insertQuery = "INSERT INTO CARDIX.ISO_MESSAGE_F63_DETAIL";
                    string firstParams = "(ISO_MESSAGE_ID,TAG,VALUE)";
                    string lastParams = null;

                    if (obj.TagStr != "09" && obj.TagStr != "17" && obj.TagStr != "22")
                        FormattedString = Encoding.UTF8.GetString(obj.Value);
                    else
                        FormattedString = obj.ValueStr;

                    lastParams = string.Format("VALUES ('{0}','{1}','{2}'", IsoMessageID, obj.TagStr, FormattedString);
                    lastParams += ") ";

                    insertQuery += firstParams + lastParams;

                    using (UnitOfWork unitOfWork = new UnitOfWork())
                    {
                        unitOfWork.IsoMessageRepository.Insert(query: insertQuery);
                        unitOfWork.Commit();
                    }

                }
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = string.Format("Field 63 Parse Error:{0}", ex)
                });
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Field 63 Parse Error:{0}", ex));
            }
        }
        private void InsertISODetail(IsoMsgContainer isoMsgContainer, long ParentID)
        {
            
            byte FieldNumber = 0x00;
            byte[] valueF63 = new byte[1024];
            string insertQuery = "INSERT INTO CARDIX.ISO_MESSAGE_DETAIL ";
            string firstParams = "(MTI,F_01,INSERTDATE,RAW_ISO_MESSAGE,ISO_MESSAGE_ID,";
            string lastParams = string.Format("VALUES ('{0}','{1}',{2},'{3}','{4}',", isoMsgContainer.Mti.ToString(), Helper.TLV.Utils.Function.ToHexStr(isoMsgContainer.Bitmap, 0, isoMsgContainer.Bitmap.Count()), "GETDATE()", isoMsgContainer.RequestHexMessage, ParentID);

            foreach (var iso8583Field in isoMsgContainer.Fields)
            {
                string fieldName = string.Format("F_{0},", iso8583Field.Number.ToString("D2"));
                string fieldValue = null;

                byte[] value = iso8583Field.Value as byte[];
                
                FieldNumber = iso8583Field.Number;

                if (iso8583Field.Format == Enums.FieldFormat.Byte || iso8583Field.Format == Enums.FieldFormat.AlphaNumericSpecial)
                {
                    if (value != null)
                    {
                        fieldValue = string.Format("'{0}',", Utils.Function.ToHexStr(value, 0, value.Count()));

                        if (FieldNumber == 63)
                            valueF63 = value;
                    }
                    else
                    {
                        if(iso8583Field.Format == Enums.FieldFormat.AlphaNumericSpecial)
                            fieldValue = string.Format("'{0}',", iso8583Field.Value.ToString());
                        else
                            fieldValue = string.Format("'{0}',", Utils.Function.ToHexStr(Encoding.UTF8.GetBytes(iso8583Field.Value.ToString()), 0, Encoding.UTF8.GetBytes(iso8583Field.Value.ToString()).Count()));
                    }
                    
                }
                else
                    fieldValue = string.Format("'{0}',", iso8583Field.Value.ToString());

                

                firstParams += fieldName;
                lastParams += fieldValue;
            }

            firstParams = firstParams.Remove(firstParams.Length - 1);
            lastParams = lastParams.Remove(lastParams.Length - 1);

            firstParams += ") ";
            lastParams += ") ";

            insertQuery += firstParams + lastParams;

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.IsoMessageRepository.Insert(query: insertQuery);
                unitOfWork.Commit();
            }

            if (FieldNumber == 63)
                ParseAndInsertField63(valueF63, ParentID);

        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}