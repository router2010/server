using System;
using System.Collections.Generic;

namespace Verisoft.CardixNET.TMS.Helper.TLV
{
    public sealed class Utils
    {
        private Utils()
        {

        }

        private static Utils instance = null;

        public static Utils Function
        {
            get
            {
                if (instance == null)
                {
                    instance = new Utils();
                }
                return instance;
            }
        }

        public string ToHexStr(string Mesaj, byte[] inData, int inLen)
        {
            string output = Mesaj;

            if (inData == null)
                return output;

            if (inData.Length < inLen)
                return output;

            for (int i = 0; i < inLen; ++i)
                output = output + String.Format("{0:X02} ", inData[i]);

            return output;
        }

        public string ToHexStr(byte[] inData, int ofset, int inLen)
        {
            string output = "";

            if (inData == null)
                return output;

            if (inData.Length < ofset + inLen)
                return output;

            for (int i = 0; i < inLen; ++i)
                output = output + String.Format("{0:X02}", inData[ofset + i]);

            return output;
        }

        public byte[] HexToByteArray(String hexString)
        {
            hexString = hexString.Replace(" ", "");
            int NumberChars = hexString.Length;
            byte[] bytes = new byte[NumberChars / 2];

            for (int i = 0; i < NumberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }

            return bytes;
        }

        public byte[] BufferConcat(byte[] inData1, byte[] inData2)
        {
            List<byte> tmp = new List<byte>();
            tmp.AddRange(inData1);
            tmp.AddRange(inData2);
            return tmp.ToArray();
        }
    }
}
