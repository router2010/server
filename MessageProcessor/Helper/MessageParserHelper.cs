using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public static class MessageParserHelper
    {
        public static BitArray ReverseBitArray(ref BitArray baToReverse)
        {
            if (baToReverse == null)
            {
                return null;
            }
            if (baToReverse.Length == 0)
            {
                return baToReverse;
            }
            if (baToReverse.Length % 8 != 0)
            {
                throw new MessageParsingException("Incorrect BitArray length.");
            }
            BitArray tempBA = new BitArray(baToReverse.Length);
            for (byte i = 0; i < baToReverse.Length - 1; i += 8)
            {
                for (byte j = 0; j < 8; j++)
                {
                    tempBA[i + j] = baToReverse[i + (7 - j)];
                }
            }
            return tempBA;
        }

        public static string HexToString(ref byte[] byteArray, ushort startIndex, ushort length, bool addSpace)
        {
            string lStr = "";
            if (byteArray == null)
            {
                return lStr;
            }
            if (byteArray.Length == 0)
            {
                return lStr;
            }
            if (startIndex >= byteArray.Length)
            {
                throw new MessageParsingException("StartIndex is greater than the array length.");
            }
            if (startIndex + length - 1 >= byteArray.Length)
            {
                throw new MessageParsingException("StartIndex + MinLength is greater than the array length");
            }
            for (ushort i = startIndex; i < startIndex + length; i++)
            {
                lStr = lStr + byteArray[i].ToString("X2");
                if (addSpace)
                {
                    lStr = lStr + " ";
                }
            }
            return lStr.Trim();
        }

        public static byte[] HexStr2ByteArray(string sourceStr)
        {
            byte[] locBytes = new byte[sourceStr.Length / 2];
            try
            {
                for (short i = 0; i < locBytes.Length; i++)
                {
                    locBytes[i] = Convert.ToByte(sourceStr.Substring(i * 2, 2), 16);
                }
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Processor Exception:{0}", ex)
                });
                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                throw;
            }
            return locBytes;
        }

        public static string ByteArrayToHexString(short fieldId, IsoMsgContainer isoMsgContainer)
        {
            var pinBlock = GetParsedFieldValue(fieldId, isoMsgContainer) as byte[];
            return (pinBlock != null) ? ByteArrayToHexString(pinBlock, false) : null;
        }

        public static string ByteArrayToHexString(byte[] byteArray, bool asDecimal)
        {
            string result = string.Empty;

            if (byteArray == null)
                return result;

            for (int i = 0; i < byteArray.Length; ++i)
            {
                if (asDecimal == false)
                    result += string.Format("{0:X2}", byteArray[i]);
                else
                    result += byteArray[i].ToString("00");
            }
            return result;
        }

        public static byte[] HexStringToByteArray(string input, bool asDecimal)
        {
            if (input.Length % 2 != 0)
                throw new ArgumentException("Input string length cannot be odd.");

            if (input.Contains('\0'))
                input = input.Remove(input.IndexOf('\0'), input.Length - input.IndexOf('\0'));

            var list = new List<byte>();
            byte k = 0;

            for (int i = 0; i < input.Length; i += 2)
            {
                if (asDecimal == true)
                    k = (byte)Int16.Parse(input.Substring(i, (input.Length - i) > 1 ? 2 : 1));
                else
                {
                    string s = input.Substring(i, 2);
                    k = (byte)Int16.Parse(s, NumberStyles.AllowHexSpecifier);
                }
                list.Add(k);
            }
            return list.ToArray();
        }

        public static byte[] GetFieldLength(Iso8583Field tempField)
        {
            string locStr = tempField.Value.ToString().Length.ToString("D" + (Math.Round((decimal)tempField.MaxLength.ToString().Length / 2, MidpointRounding.AwayFromZero) * 2));
            byte[] locBytes = HexStr2ByteArray(locStr);
            return locBytes;
        }

        public static string ArrangeOddValue(object value, int length)
        {
            if (length != 0)
            {
                decimal valueDecimal;
                if (Decimal.TryParse(value.ToString(), out valueDecimal))
                {
                    if (valueDecimal % 1 != 0)
                    {
                        long vv = (long)(valueDecimal * 100);

                        value = vv.ToString().PadLeft(length, '0');
                    }
                    else
                    {
                        value = value.ToString().Replace(",", "").Replace(".", "").PadLeft(length, '0');
                    }
                }
                else
                {
                    value = value.ToString().Replace(",", "").Replace(".", "").PadLeft(length, '0');
                }
            }

            if (value.ToString().Length % 2 != 0)
                value = string.Format("{0}{1}", "0", value);

            return value.ToString();
        }

        public static string ByteArrayToString(byte[] byteArray)
        {
            return Encoding.GetEncoding(1254).GetString(byteArray, 0, byteArray.Length);
        }

        public static byte[] GetAsBCD(int source)
        {
            return GetAsBCD(source, 2);
        }

        public static byte[] GetAsBCD(int source, int byteLength)
        {
            return HexStringToByteArray(source.ToString(string.Format("d{0}", byteLength * 2)), false);
        }

        public static int GetFromBCD(byte[] bytes)
        {
            string temp = ByteArrayToHexString(bytes, false);
            int retval = Int32.Parse(temp);
            return retval;
        }

        public static object GetParsedFieldValue(short fieldId, IsoMsgContainer isoMsgContainer)
        {
            Iso8583Field iso8583Field = isoMsgContainer.Fields.SingleOrDefault(t => t.Number == fieldId);
            if (iso8583Field.Value != null)
                return iso8583Field.Value;

            return null;
        }

        public static object GetParsedFieldValue(this IsoMsgContainer isoMsgContainer, short fieldNumber)
        {
            Iso8583Field iso8583Field = isoMsgContainer.Fields.SingleOrDefault(t => t.Number == fieldNumber);
            if (iso8583Field.Value != null)
                return iso8583Field.Value;

            return null;
        }

        public static byte[] GetParserSimpleResponseMessage(MtiStruct mtiStruct, string responseCode, string responseMessage, bool isPureLog)
        {
            if (isPureLog)
            {
                return Encoding.Default.GetBytes("ERR");
            }

            byte[] returnMessage = new byte[12];

            returnMessage[0] = (byte)(((byte)mtiStruct.Version * 16) + (byte)mtiStruct.Class);
            returnMessage[1] = (byte)(((byte)(mtiStruct.Function + 1) * 16) + (byte)mtiStruct.Origin);

            //00 00 00 00 02 00 00 00

            byte[] mti = { 0x00, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00 };

            Array.Copy(mti, 0, returnMessage, 2, mti.Length);

            byte[] returnResponseCode = Encoding.Default.GetBytes(responseCode);

            Array.Copy(returnResponseCode, 0, returnMessage, 10, returnResponseCode.Length);

            return returnMessage;
        }

        public static object GetDefaultValue(Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);
            if (t == typeof(string))
                return string.Empty;
            return null;
        }
    }
}