using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public static class CommonHelper
    {
        public static byte[] CombineByteArrays(params byte[][] arrays)
        {
            var rv = new byte[arrays.Sum(a => a.Length)];
            var offset = 0;
            foreach (var array in arrays)
            {
                Buffer.BlockCopy(array, 0, rv, offset, array.Length);
                offset += array.Length;
            }
            return rv;
        }

        public static string GenerateRandomNumber(int floor)
        {
            var min = "1";
            var max = "9";
            for (var i = 0; i < floor - 1; i++)
            {
                min += "0";
                max += "9";
            }
            var random = new Random();
            return random.Next(Convert.ToInt32(min), Convert.ToInt32(max)).ToString();
        }

        public static byte[] PadForMultOf8ByteToByte(byte[] source)
        {
            if (source == null)
                return null;

            List<byte> temp = new List<byte>();
            temp.InsertRange(0, source);
            int complementer = 8 - source.Length % 8;
            byte[] padChar = Encode.Pack(complementer.ToString("X2"));
            for (int i = 0; i < complementer; i++)
            {
                temp.Insert(temp.Count, padChar[0]);
            }

            return temp.ToArray();
        }
    }
}