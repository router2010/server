using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS
{
    internal class Program
    {
        static X509Certificate2 serverCertificate = null; // For SSL certificate

        internal static Logger.Logger LogClass = new Logger.Logger();
        internal static Logger.Trace TraceClass = new Logger.Trace();

        private static readonly int ListenerPort = int.Parse(ConfigurationManager.AppSettings["ListenerPort"]);
        private static readonly TcpListener TcpServerListener = new TcpListener(IPAddress.Any, ListenerPort);

        internal static string ConstApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        internal static string ServiceName = ConfigurationManager.AppSettings["ServiceName"];
        internal static string ConstApplicationVersion = string.Format("v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version);
        internal static bool TraceEnabled = bool.Parse(ConfigurationManager.AppSettings["TraceEnabled"]);
        internal static bool TLSActive = bool.Parse(ConfigurationManager.AppSettings["TLSActive"]);
        internal static string TLSCertificateName = ConfigurationManager.AppSettings["TLSCertificateName"];
        internal static string TLSCertificatePassword = ConfigurationManager.AppSettings["TLSCertificatePassword"];



        private static Thread _logThread;
        private static Thread _traceThread;

        private static Thread _inboundThread;


        private static readonly ManualResetEvent _manualResetEvent = new ManualResetEvent(false);
        private static readonly ManualResetEvent _closeProgramEvent = new ManualResetEvent(false);


        private static void Main(string[] args)
        {
            serverCertificate = new X509Certificate2(TLSCertificateName, TLSCertificatePassword); // TODO these details will store in the config file.

            Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
            Process.GetCurrentProcess().PriorityBoostEnabled = true;

            IsoMessageHelper isoMessageHelper = new IsoMessageHelper();

            TcpServerListener.Server.DontFragment = true;
            TcpServerListener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, 60000);


            StartLogger();

            TraceClass.AddTraceIf(TraceEnabled, "Logger Started");

            StartTrace();

            TraceClass.AddTraceIf(TraceEnabled, "Trace Started");

            TcpServerListener.Start();

            TraceClass.AddTraceIf(TraceEnabled, string.Format("Listener Started Port:{0}", ListenerPort));

            Console.WriteLine("Starting Broker Server");
            Console.WriteLine("Starting Listening Port {0}", ListenerPort);

            EventLog.WriteEntry(ServiceName, "Service Started Successfully", EventLogEntryType.Information);

            _inboundThread = new Thread(StartInboundConnection)
            {
                IsBackground = true,
                Name = "Inbound Connection Listener Thread"
            };

            _inboundThread.Start();

            _closeProgramEvent.WaitOne();
        }

        private static void ReadDataFromClient(TcpClient tcpClient)
        {
            NetworkStream _posStream = null;
            MessageListener messageListener = null;

            var readBuffer = new byte[5192];
            try
            {
                while (tcpClient.Connected)
                {
                    _posStream = tcpClient.GetStream();
                    _posStream.ReadTimeout = 30 * 1000;
                    if ((!_posStream.CanRead))
                        return;

                    int readBytes = 0;
                    //while(tcpClient.Client.Available>0)
                    readBytes = _posStream.Read(readBuffer, readBytes, 5192);

                    if (readBytes > 0)
                    {
                        byte[] onlyData = new byte[readBytes];
                        Array.Copy(readBuffer, onlyData, readBytes);

                        TraceClass.AddTraceIf(TraceEnabled, string.Format("New message arrived:{0}", MessageParserHelper.ByteArrayToHexString(onlyData, false)));

                        messageListener = new MessageListener();

                        var responseMessage = messageListener.MessageHandler(onlyData.Skip(2).ToArray());

                        TraceClass.AddTraceIf(TraceEnabled, string.Format("Response message sent to client :{0}", MessageParserHelper.ByteArrayToHexString(onlyData, false)));

                        _posStream.Write(responseMessage, 0, responseMessage.Length);
                    }
                    else
                        break;
                }
            }
            catch (System.Exception ex)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Exception:{0}", ex)
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception:{0}", ex));
            }
            finally
            {
                if (_posStream != null)
                    _posStream.Dispose();
                if (tcpClient != null)
                    tcpClient.Close();
            }
        }

        private static void ReadDataFromClientSSL(TcpClient tcpClient)
        {
            SslStream sslStream = new SslStream(tcpClient.GetStream(), true, ValidateRemoteCertificate, null, EncryptionPolicy.RequireEncryption);

            var readBuffer = new byte[5192];
            try
            {
                sslStream.AuthenticateAsServer(serverCertificate, true, SslProtocols.Tls12, false);
                sslStream.ReadTimeout = 30 * 1000;

                while (tcpClient.Connected)
                {
                    var readBytes = sslStream.Read(readBuffer, 0, 5192);
                    sslStream.Flush();
                    if (readBytes > 0)
                    {
                        byte[] onlyData = new byte[readBytes];
                        Array.Copy(readBuffer, onlyData, readBytes);

                        if (onlyData.Length == 0)
                            throw new NullReferenceException($"only data field is null");

                        TraceClass.AddTraceIf(TraceEnabled, string.Format("New message arrived:{0}", MessageParserHelper.ByteArrayToHexString(onlyData, false)));

                        var responseMessage = new MessageListener().MessageHandler(onlyData.Skip(2).ToArray());

                        TraceClass.AddTraceIf(TraceEnabled, string.Format("Response message sent to client :{0}", MessageParserHelper.ByteArrayToHexString(onlyData, false)));

                        sslStream.Write(responseMessage, 0, responseMessage.Length);
                    }
                    else
                        break;
                }
            }
            catch (AuthenticationException e)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Exception:{0}", e.Message)
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception:{0}", e.Message));

                Console.WriteLine("Authentication failed - closing the connection.");
            }
            catch (System.Exception ex)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Exception:{0}", ex)
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception:{0}", ex));
            }
            finally
            {
                if (tcpClient != null)
                    tcpClient.Close();

                if (sslStream != null)
                    sslStream.Close();
            }
        }

        private static void StartLogger()
        {
            try
            {
                _logThread = new Thread(() => LogClass.LogHandler(ServiceName))
                {
                    IsBackground = true,
                    Name = "PROCESSOR LOGGER THREAD"

                };
                _logThread.Start();

                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Info,
                    Type = LogType.Global,
                    Message = string.Format("Logger Started at {0} \n Application Name:{1} \n Application Path:{2} \n Application Version:{3}", DateTime.Now, ServiceName, ConstApplicationPath, ConstApplicationVersion)
                });
            }
            catch (System.Exception ex)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = ex.StackTrace
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception Occured:{0}", ex));
                EventLog.WriteEntry(ServiceName, string.Format("Logger Error:{0}", ex), EventLogEntryType.Error);
            }
        }

        private static void StartTrace()
        {
            if (!TraceEnabled) return;

            try
            {
                _traceThread = new Thread(() => TraceClass.TraceHandler(ServiceName))
                {
                    IsBackground = true,
                    Name = "PROCESSOR TRACE THREAD"
                };
                _traceThread.Start();

                TraceClass.AddTrace(string.Format("Trace Started at {0} \n Application Name:{1} \n Application Path:{2} \n Application Version:{3}", DateTime.Now, ServiceName, ConstApplicationPath, ConstApplicationVersion));
            }
            catch (System.Exception ex)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = ex.StackTrace
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception Occured:{0}", ex));
                EventLog.WriteEntry(ServiceName, string.Format("Logger Error:{0}", ex), EventLogEntryType.Error);
            }
        }

        private static void StartInboundConnection()
        {
            while (true)
            {
                int threadSleep = int.Parse(ConfigurationManager.AppSettings["ThreadSleep"]);
                Thread.Sleep(threadSleep);
                try
                {
                    TcpServerListener.BeginAcceptTcpClient(new AsyncCallback(DoAcceptTcpClientCallback), TcpServerListener);

                    _manualResetEvent.WaitOne();
                }
                catch (System.Exception ex)
                {
                    LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Exception,
                        Type = LogType.Global,
                        Message = ex.StackTrace
                    });
                    TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception Occured:{0}", ex));
                    _closeProgramEvent.Set();
                }
            }
        }

        private static void DoAcceptTcpClientCallback(IAsyncResult ar)
        {
            try
            {
                TcpClient _clientDevice = new TcpClient();

                _manualResetEvent.Set();

                var listener = (TcpListener)ar.AsyncState;

                _clientDevice = listener.EndAcceptTcpClient(ar);

                TraceClass.AddTraceIf(TraceEnabled, string.Format("New Connection Arrived:{0}", _clientDevice.Client.RemoteEndPoint));

                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Info,
                    Type = LogType.Global,
                    Message = string.Format("New Connection Arrived:{0}", _clientDevice.Client.RemoteEndPoint)
                });

                if (TLSActive)
                {
                    var clientThread = new Thread(() => ReadDataFromClientSSL(_clientDevice))
                    {
                        IsBackground = true,
                        Name = _clientDevice.Client.RemoteEndPoint.ToString()
                    };
                    clientThread.Start();
                }
                else
                {
                    var clientThread = new Thread(() => ReadDataFromClient(_clientDevice))
                    {
                        IsBackground = true,
                        Name = _clientDevice.Client.RemoteEndPoint.ToString()
                    };
                    clientThread.Start();
                }
            }
            catch (System.Exception ex)
            {
                LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Global,
                    Message = ex.StackTrace
                });
                TraceClass.AddTraceIf(TraceEnabled, string.Format("Exception Occured:{0}", ex));
                throw;
            }
        }

        public static bool ValidateRemoteCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            if (sslPolicyErrors == SslPolicyErrors.None)
                return true;

            if (sslPolicyErrors == SslPolicyErrors.RemoteCertificateNotAvailable)
                return true;  // client did not send his certificate

            return true; //ignore expired certificate
        }
    }
}