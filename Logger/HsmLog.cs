using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Verisoft.Logger
{
    public class HsmLog : IHsmLogger
    {
        internal object hsmLockObject = new object();
        internal List<KeyValuePair<DateTime, string>> hsmLogBuffer = new List<KeyValuePair<DateTime, string>>();
        private readonly string HsmLogPath = ConfigurationManager.AppSettings["HsmLogPath"];

        public void AddHsmLog(string message)
        {
            var hsmLogTime = DateTime.Now;

            lock (hsmLockObject)
                hsmLogBuffer.Add(new KeyValuePair<DateTime, string>(hsmLogTime, message));
        }

        public void AddHsmLogIf(bool HsmLogEnabled, string message)
        {
            if (HsmLogEnabled == false)
                return;

            var hsmLogTime = DateTime.Now;

            lock (hsmLockObject)
                hsmLogBuffer.Add(new KeyValuePair<DateTime, string>(hsmLogTime, message));
        }


        public KeyValuePair<DateTime, string> GetNextHSMLog()
        {
            bool hsmLogPresent = true;
            lock (hsmLockObject)
                hsmLogPresent = hsmLogBuffer.Any();

            if (hsmLogPresent == false)
                return new KeyValuePair<DateTime, string>(DateTime.Now, "NULL");

            var tempHSMLog = new KeyValuePair<DateTime, string>();

            lock (hsmLockObject)
            {
                tempHSMLog = hsmLogBuffer.First();
                hsmLogBuffer.Remove(tempHSMLog);
            }

            return tempHSMLog;
        }

        public void HsmLogHandler(string serviceName)
        {
            try
            {
                while (true)
                {
                    var hsmLogPresent = false;
                    lock (hsmLockObject)
                        hsmLogPresent = hsmLogBuffer.Any();

                    if (hsmLogPresent == false)
                        Thread.Sleep(10);

                    var log = GetNextHSMLog();
                    if (log.Value == "NULL")
                        continue;

                    var orgTime = log.Key;

                    var currentTraceFolder = string.Format("{0}\\HsmLog_{1:yyyyMMdd}", HsmLogPath, orgTime);

                    if (Directory.Exists(currentTraceFolder) == false)
                        Directory.CreateDirectory(currentTraceFolder);

                    var strFileName = string.Format("{0}\\T_{1:00}_{2:00000}.trace", currentTraceFolder, orgTime.ToString("HH"), Thread.CurrentThread.ManagedThreadId);
                    string tmpStr = log.Key.ToString("dd.MM.yyyy HH:mm:ss:fff") + " -> " + log.Value;

                    using (StreamWriter sw = new StreamWriter(strFileName, true))
                    {
                        sw.WriteLine(tmpStr);
                    }
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(serviceName, "HSM LOGGER THREAD TERMINATING\n" + ex, EventLogEntryType.Error);
            }
        }
    }
}