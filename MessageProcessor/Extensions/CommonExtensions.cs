using System;
using System.Linq;
using System.Text;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions
{
    public static class CommonExtensions
    {
        public static byte[] GetBytesArrayinUtf8(this string dt)
        {
            return Encoding.UTF8.GetBytes(dt);
        }

        public static string PadRightForMultOf8ByteToStringWithZero(this string source)
        {
            if (string.IsNullOrEmpty(source))
                return string.Empty;

            var length = 8 - source.Length % 8;
            var builder = new StringBuilder(length);
            if (length == 8) return string.Concat(source, builder.ToString());
            for (var i = 0; i < length; i++) builder.Append("0");

            return string.Concat(source, (object)builder.ToString());
        }

        public static string PadRightForMultOf8ByteToStringWith80(this string source)
        {
            if (string.IsNullOrEmpty(source))
                return string.Empty;

            var length = 8 - source.Length % 8;
            var builder = new StringBuilder(length);
            if (length == 8) return string.Concat(source, builder.ToString());
            builder.Append("80");
            for (var i = 0; i < length - 2; i++)
                builder.Append("0");

            return string.Concat(source, builder.ToString());
        }

        public static string GetRandomAuthCode()
        {
            const string chars = "0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GetRandomRRN()
        {
            const string chars = "0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}