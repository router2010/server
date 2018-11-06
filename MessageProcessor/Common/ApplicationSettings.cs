
using System.Configuration;

namespace Verisoft.CardixNET.TMS.Common
{
    public static class ApplicationSettings
    {
        public static string VtermAcquirerTermIdExtendedDataElements
        {
            get { return ConfigurationManager.AppSettings["VtermAcquirerTermIdExtendedDataElements"]; }
        }

        public static class Encryption
        {
            public static string Password
            {
                get { return ConfigurationManager.AppSettings["EncryptionPassword"]; }
            }
            public static string Salt
            {
                get { return ConfigurationManager.AppSettings["EncryptionSalt"]; }
            }
        }

        public static class LoggerSettings
        {
            public static string LoggerPath
            {
                get { return ConfigurationManager.AppSettings["LoggerPath"]; }
            }
            public static string TracePath
            {
                get { return ConfigurationManager.AppSettings["TracePath"]; }
            }

            public static string HsmLogPath
            {
                get { return ConfigurationManager.AppSettings["HsmLogPath"]; }
            }
        }
    }
}