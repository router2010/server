
using System.Configuration;
using System.IO;

namespace Verisoft.CardixNET.TMS.Common
{
    public sealed class ApplicationSettings
    {
        private ApplicationSettings()
        {
          
        }

        private static ApplicationSettings instance = null;

        public static ApplicationSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ApplicationSettings();
                }
                return instance;
            }
        }

        public string VtermAcquirerTermIdExtendedDataElements
        {
            get { return ConfigurationManager.AppSettings["VtermAcquirerTermIdExtendedDataElements"]; }
        }

        
        public string EncryptionPassword
        {
            get { return ConfigurationManager.AppSettings["EncryptionPassword"]; }
        }

        public string EncryptionSalt
        {
            get { return ConfigurationManager.AppSettings["EncryptionSalt"]; }
        }
                
        public string LoggerPath
        {
            get { return ConfigurationManager.AppSettings["LoggerPath"]; }
        }

        public string LoggerTracePath
        {
            get { return ConfigurationManager.AppSettings["TracePath"]; }
        }

        public string LoggerHsmLogPath
        {
            get { return ConfigurationManager.AppSettings["HsmLogPath"]; }
        }

        public int ListenerPort
        {
            get { return int.Parse(ConfigurationManager.AppSettings["ListenerPort"]); }
        }

        public string ConstApplicationPath
        {
            get { return Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location); }
        }

        public string ServiceName
        {
            get { return ConfigurationManager.AppSettings["ServiceName"]; }
        }

        public string ConstApplicationVersion
        {
            get { return string.Format("v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version); }
        }

        public bool TraceEnabled
        {
            get { return bool.Parse(ConfigurationManager.AppSettings["TraceEnabled"]); }
        }

        public bool TLSActive
        {
            get { return bool.Parse(ConfigurationManager.AppSettings["TLSActive"]); }
        }

        public string TLSCertificateName
        {
            get { return ConfigurationManager.AppSettings["TLSCertificateName"]; }
        }

        public string TLSCertificatePassword
        {
            get { return ConfigurationManager.AppSettings["TLSCertificatePassword"]; }
        }

    }
}