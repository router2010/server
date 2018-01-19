using System;
using System.Net.Sockets;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public static class HsmMessagingHelper
    {
        public static ServiceEntityResponse<HsmMessage> HsmMessaging(byte[] requestMessage, string hsmIpAddress, int hsmPort)
        {
            var serviceEntityResponseForHsmMessaging = new ServiceEntityResponse<HsmMessage>();
            TcpClient client = null;
            NetworkStream stream = null;
            try
            {
                var lupper = (byte)(requestMessage.Length / 256);
                var llower = (byte)(requestMessage.Length % 256);
                var data = new byte[requestMessage.Length + 2];
                data[0] = lupper;
                data[1] = llower;
                Array.Copy(requestMessage, 0, data, 2, requestMessage.Length);

                client = new TcpClient(hsmIpAddress, hsmPort);
                stream = client.GetStream();
                stream.Write(data, 0, data.Length);

                data = new byte[1024];
                var bytes = stream.Read(data, 0, data.Length) - 2;

                Buffer.BlockCopy(data, 2, data, 0, bytes);

                Array.Resize(ref data, bytes);

                var message = new HsmMessage
                {
                    ReturnBytes = data
                };

                serviceEntityResponseForHsmMessaging.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                serviceEntityResponseForHsmMessaging.EntityData = message;
            }
            catch (SocketException)
            {
                serviceEntityResponseForHsmMessaging.ResponseCode = ResponseCodesInternal.HSM_CONNECTION_ERROR;
                serviceEntityResponseForHsmMessaging.ResponseMessage = "No Connection with HSM";
            }
            catch (System.Exception ex)
            {
                serviceEntityResponseForHsmMessaging.ResponseCode = ResponseCodesInternal.SYSTEM_ERROR;
                serviceEntityResponseForHsmMessaging.ResponseMessage = ex.Message;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
                if (client != null)
                    client.Close();
            }
            return serviceEntityResponseForHsmMessaging;
        }
    }
}