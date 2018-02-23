using System.Collections.Generic;
using System.Linq;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions
{
    public static class CommonExtensions
    {
        public static IEnumerable<byte[]> Split(this List<byte> value, int bufferLength)
        {
            int countOfArray = value.Count / bufferLength;
            if (value.Count % bufferLength > 0)
                countOfArray++;
            for (int i = 0; i < countOfArray; i++)
            {
                yield return value.Skip(i * bufferLength).Take(bufferLength).ToArray();
            }
        }
    }
}