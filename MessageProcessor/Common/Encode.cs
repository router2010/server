using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;

namespace Verisoft.CardixNET.TMS.Common
{
    // <summary>
    // Summary description for Encoding.
    // </summary>
    // 
    public sealed class Encode
    {
        private Encode()
        {

        }

        private static Encode instance = null;

        public static Encode Utility
        {
            get
            {
                if (instance == null)
                {
                    instance = new Encode();
                }
                return instance;
            }
        }


        private readonly byte[] HexDigits = { 0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46 };

        public bool IsHex(string data)
        {
            if (data == null)
                return false;
            if (data.Length == 0)
                return false;

            return Regex.IsMatch(data, "^[0-9a-fA-F]*$");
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
                var hex = new string(new[] { hexData[j], hexData[j + 1] });
                binaryData[i] = byte.Parse(hex, NumberStyles.HexNumber);
                j = j + 2;
            }
            return binaryData;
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

        public int Pack(byte[] dst, int dstStart, byte[] src)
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

        public byte[] Pack(string hexData, out int discarded)
        {
            discarded = 0;
            StringBuilder clearData = new StringBuilder();
            // remove all none A-F, 0-9, characters
            foreach (var ch in hexData)
            {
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
                var hex = new string(new[] { clearData[j], clearData[j + 1] });
                binaryData[i] = byte.Parse(hex, NumberStyles.HexNumber);
                j = j + 2;
            }
            return binaryData;
        }

        public byte[] GetAsciiBytes(string s)
        {
            ASCIIEncoding ae = new ASCIIEncoding();
            return ae.GetBytes(s);
        }

        public byte[] GetUTF8Bytes(string s)
        {
            UTF8Encoding ub = new UTF8Encoding();
            return ub.GetBytes(s);
        }

        public byte[] HexStr2ByteArray(string sourceStr)
        {
            if (string.IsNullOrEmpty(sourceStr))
                return null;

            byte[] locBytes = new byte[sourceStr.Length / 2];
            for (short i = 0; i < locBytes.Length; i++)
            {
                locBytes[i] = Convert.ToByte(sourceStr.Substring(i * 2, 2), 16);
            }
            return locBytes;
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
                if (asDecimal)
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

        public string ByteArrayToString(byte[] byteArray)
        {
            return Encoding.GetEncoding(1254).GetString(byteArray, 0, byteArray.Length);
        }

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

        public byte[] GetLength(int length)
        {
            List<byte> lengthBytes = new List<byte>();

            if (length > 0x7F)
            {
                if (length > 0xFF)
                {
                    lengthBytes.Add((byte)0x82);
                    lengthBytes.Add((byte)(length / 256));
                    lengthBytes.Add((byte)(length % 256));
                }
                else
                {
                    lengthBytes.Add((byte)0x81);
                    lengthBytes.Add((byte)length);
                }
            }
            else
                lengthBytes.Add((byte)length);

            return lengthBytes.ToArray();
        }

        public IEnumerable<byte[]> Split(List<byte> value, int bufferLength)
        {
            int countOfArray = value.Count / bufferLength;
            if (value.Count % bufferLength > 0)
                countOfArray++;
            for (int i = 0; i < countOfArray; i++)
            {
                yield return value.Skip(i * bufferLength).Take(bufferLength).ToArray();
            }
        }

        public T DeepClone<T>(T obj)
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                ms.Position = 0;

                return (T)formatter.Deserialize(ms);
            }
        }
    }
}