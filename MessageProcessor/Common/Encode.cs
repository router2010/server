using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    // <summary>
    // Summary description for Encoding.
    // </summary>
    // 
    public static class Encode
    {
        public static readonly byte[] HexDigits = { 0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46 };

        public static bool IsHex(string data)
        {
            if (data == null)
                return false;
            if (data.Length == 0)
                return false;

            return Regex.IsMatch(data, "^[0-9a-fA-F]*$");
        }
        public static byte[] GetBytes(string s)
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

        public static byte[] Pack(string hexData)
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
        public static string PackUnpackedString(string unpacked)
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

        public static byte[] Pack(string hexData, out int discarded)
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

        static readonly byte[] HexMap = {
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

        public static int Pack(byte[] dst, int dstStart, byte[] src)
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

        public static void UnPackBytesB(byte[] binaryData, int srcOffs, byte[] dstBuf, int dstOffs, int count)
        {
            int j = dstOffs;
            for (int i = srcOffs; i < srcOffs + count; i++)
            {
                byte x = binaryData[i];
                dstBuf[j++] = HexDigits[x >> 4];
                dstBuf[j++] = HexDigits[x & 15];
            }
        }

        public static string UnPack(byte[] binaryData, int offset, int length)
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
        public static string UnPack(byte[] binaryData)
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
        public static string UnPack(byte[] binaryData, IFormatProvider format)
        {
            StringBuilder hexData = new StringBuilder();
            foreach (byte binary in binaryData)
            {
                hexData.Append(binary.ToString(format));
            }
            return hexData.ToString();
        }

        public static byte[] Pad(byte[] source, int length, byte pad)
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

        public static string XOR(string s1, string s2)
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

        public static byte[] XOR(byte[] b1, byte[] b2)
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
    }
}