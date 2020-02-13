using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Config;
using Verisoft.CardixNET.TMS.Exception;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS.Helper
{
    public sealed  class MessageParse
    {
        private MessageParse()
        {

        }

        private static MessageParse instance = null;

        public static MessageParse Helper
        {
            get
            {
                if (instance == null)
                {
                    instance = new MessageParse();
                }
                return instance;
            }
        }
        public BitArray ReverseBitArray(ref BitArray baToReverse)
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

        public string HexToString(ref byte[] byteArray, ushort startIndex, ushort length, bool addSpace)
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

        public byte[] HexStr2ByteArray(string sourceStr)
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
                Program.TraceClass.AddTraceIf(ApplicationSettings.Instance.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                throw;
            }
            return locBytes;
        }

        public string HexStringToString(string hexString)
        {
            if (hexString == null || (hexString.Length & 1) == 1)
            {
                throw new ArgumentException();
            }
            var sb = new StringBuilder();
            for (var i = 0; i < hexString.Length; i += 2)
            {
                var hexChar = hexString.Substring(i, 2);
                sb.Append((char)Convert.ToByte(hexChar, 16));
            }

            return sb.ToString();
        }

        public string[] SplitStringByLength(string value, int length)
        {
            int strLength = value.Length;
            int strCount = (strLength + length - 1) / length;
            string[] result = new string[strCount];
            for (int i = 0; i < strCount; ++i)
            {
                result[i] = value.Substring(i * length, Math.Min(length, strLength));
                strLength -= length;
            }
            return result;
        }

        public string ByteArrayToHexString(byte[] byteArray, bool asDecimal)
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

        public byte[] HexStringToByteArray(string input, bool asDecimal)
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

        public string ArrangeOddValue(object value, int length)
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

        public byte[] GetParserSimpleResponseMessage(MtiStruct mtiStruct, string responseCode, bool isPureLog)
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

        public readonly byte[] HexDigits = { 0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46 };

        public bool IsHex(string data)
        {
            if (data == null)
                return false;
            if (data.Length == 0)
                return false;

            return Regex.IsMatch(data, "^[0-9a-fA-F]*$");
        }
        public byte[] GetBytes(string s)
        {
            ASCIIEncoding ae = new ASCIIEncoding();
            return ae.GetBytes(s);
        }

        // <summary>
        // Packs a string into binary byte array
        // </summary>
        // <exception cref="FormatException">
        // When non-hex digits in hexData
        // </exception>
        // <exception cref="ArgumentException">
        // When hexData has an odd length
        // </exception>
        // <param name="hexData">string to convert to byte array</param>
        // <returns>byte array, in the same left-to-right order as the hexString</returns>

        public byte[] Pack(string hexData)
        {
            // throw an exception if hexData is not hex encoded
            if (IsHex(hexData) == false)
                throw new FormatException("Non hex digit found");
            // if odd number of characters, throw this
            if (hexData.Length % 2 != 0)
            {
                throw new ArgumentException("Data length is odd");
            }
            byte[] binaryData = new byte[hexData.Length / 2];
            int j = 0;
            for (int i = 0; i < binaryData.Length; i++)
            {
                var hex = new String(new[] { hexData[j], hexData[j + 1] });
                binaryData[i] = byte.Parse(hex, NumberStyles.HexNumber);
                j = j + 2;
            }
            return binaryData;
        }
        public string PackUnpackedString(string unpacked)
        {
            StringBuilder sb = new StringBuilder();
            byte[] bytes = Pack(unpacked);
            foreach (byte b in bytes)
            {
                sb.Append((char)b);
            }
            return sb.ToString();
        }

        // <summary>
        // New definition of Pack.
        // </summary>
        // <param name="hexString">string to convert to byte array</param>
        // <param name="discarded">number of characters in string ignored</param>
        // <returns>byte array, in the same left-to-right order as the hexString</returns>

        public byte[] Pack(string hexData, out int discarded)
        {
            discarded = 0;
            StringBuilder clearData = new StringBuilder();
            // remove all none A-F, 0-9, characters
            for (int i = 0; i < hexData.Length; i++)
            {
                var ch = hexData[i];
                if (char.IsNumber(ch))
                    clearData.Append(ch);
                else
                    discarded++;
            }
            // if odd number of characters, discard last character
            if (clearData.Length % 2 != 0)
            {
                discarded++;
                clearData.Remove(clearData.Length - 1, 1);
            }
            byte[] binaryData = new byte[clearData.Length / 2];
            int j = 0;
            for (int i = 0; i < binaryData.Length; i++)
            {
                var hex = new string(new char[] { clearData[j], clearData[j + 1] });
                binaryData[i] = byte.Parse(hex, NumberStyles.HexNumber);
                j = j + 2;
            }
            return binaryData;
        }

        readonly byte[] HexMap = {
            255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 00
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 10
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 20
			  0,  1,  2,  3,  4,  5,  6,  7,  8,  9,255,255,255,255,255,255, // 30
			255, 10, 11, 12, 13, 14, 15,255,255,255,255,255,255,255,255,255, // 40
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 50
			255, 10, 11, 12, 13, 14, 15,255,255,255,255,255,255,255,255,255, // 60
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 70
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 80
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // 90
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // A0
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // B0
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // C0
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // D0
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255, // E0
			255,255,255,255,255,255,255,255,255,255,255,255,255,255,255,255  // F0
		};

        public  int Pack(byte[] dst, int dstStart, byte[] src)
        {
            int j = dstStart;
            int p = 0;
            int e = src.Length;
            if ((e & 1) != 0)
                return -1;

            if (2 * (dst.Length - dstStart) < e)
                e = 2 * (dst.Length - dstStart);

#if true
            while (p < e)
            {
                byte h = HexMap[src[p]]; if (h == 255) return -1;
                byte l = HexMap[src[p + 1]]; if (l == 255) return -1;
                dst[j++] = (byte)((h << 4) + l);
                p += 2;
            }

#else
			//accept odd number of digits.
			// when last digit is odd the MSB nibble of output array is set, LSB nibble leaved as is.
			while (p < e)
			{
				byte l, h;
				h = HexMap[src[p]]; if (h == 255) return -1;
				if (p < e - 1)
				{
					l = HexMap[src[p + 1]]; if (l == 255) return -1;
					dst[j++] = (byte)((h << 4) + l);
				}
				else
				{
					dst[j] = (byte)((dst[j] & 0x0F) | (h << 4));
					j++;
				}
					p += 2;
				}
#endif
            return j;
        }

        public void UnPackBytesB(byte[] binaryData, int srcOffs, byte[] dstBuf, int dstOffs, int count)
        {
            int j = dstOffs;
            for (int i = srcOffs; i < srcOffs + count; i++)
            {
                byte x = binaryData[i];
                dstBuf[j++] = HexDigits[x >> 4];
                dstBuf[j++] = HexDigits[x & 15];
            }
        }

        public string UnPack(byte[] binaryData, int offset, int length)
        {
            StringBuilder hexData = new StringBuilder();
            if (offset + length > binaryData.Length) return null;
            for (int i = offset; i < length + offset; i++)
            {
                hexData.Append(binaryData[i].ToString("X2"));
            }
            return hexData.ToString();
        }

        // <summary>
        // New Defintion of UnPack
        // </summary>
        // <param name="bytes">Input Packed Byte Array.</param>
        // <returns>returns unpacked string.</returns>
        public string UnPack(byte[] binaryData)
        {
            StringBuilder hexData = new StringBuilder();
            foreach (byte binary in binaryData)
            {
                hexData.Append(binary.ToString("X2"));
            }
            return hexData.ToString();
        }

        // <summary>
        // Unpack with segmentation
        // </summary>
        // <param name="bytes">Input Packed Byte Array.</param>
        // <returns>returns unpacked string, segmented with specified char</returns>
        public string UnPack(byte[] binaryData, IFormatProvider format)
        {
            StringBuilder hexData = new StringBuilder();
            foreach (byte binary in binaryData)
            {
                hexData.Append(binary.ToString(format));
            }
            return hexData.ToString();
        }

        public byte[] Pad(byte[] source, int length, byte pad)
        {
            int padLength = source.Length % length;
            if (padLength == 0) return source;
            byte[] paddedBytes = new byte[length + padLength];
            int i;
            for (i = 0; i < source.Length; i++)
            {
                paddedBytes[i] = source[i];
            }
            for (; i < paddedBytes.Length; i++)
            {
                paddedBytes[i] = pad;
            }
            return paddedBytes;
        }

        public string XOR(string s1, string s2)
        {
            if (s1.Length != s2.Length)
                throw new ArgumentException("ByteArray.XOR parameter1 and parameter2 must have equal length");

            if ((s1.Length % 2) != 0)
                throw new ArgumentException("ByteArray.XOR invalid length of parameters");

            byte[] ba1 = Pack(s1);
            byte[] ba2 = Pack(s2);

            byte[] ba = new byte[ba1.Length];

            for (int i = 0; i < ba1.Length; i++)
            {
                ba[i] = (byte)(ba1[i] ^ ba2[i]);
            }

            return UnPack(ba);
        }

        public byte[] XOR(byte[] b1, byte[] b2)
        {
            if (b1.Length != b2.Length)
            {
                throw new ArgumentException("ByteArray.XOR parameter1 and parameter2 must have equal length");
            }
            byte[] b = new byte[b1.Length];

            for (int i = 0; i < b1.Length; i++)
            {
                b[i] = (byte)(b1[i] ^ b2[i]);
            }

            return b;
        }

        public byte[] CRCTremol(byte[] data, int start, int len)
        {
            byte[] res = new byte[4];
            UInt32 crc, carry;
            int bit, b;

            crc = 0xFFFFFFFF;
            if (len == -1)
                len = data.Length - start;
            for (b = start; b < len; b++)
            {
                for (bit = 0; bit < 8; bit++)
                {
                    carry = crc & 1;
                    crc >>= 1;
                    if ((carry ^ ((data[b] >> bit) & 1)) != 0)
                        crc ^= 0xedb88320;
                }
            }
            crc = ~crc;
            res[0] = (byte)(crc >> 24);
            res[1] = (byte)(crc >> 16);
            res[2] = (byte)(crc >> 8);
            res[3] = (byte)crc;

            return res;
        }
    }
}