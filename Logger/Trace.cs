using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Verisoft.Logger
{
    public class Trace : ITrace
    {
        private readonly object traceLock = new object();
        internal List<KeyValuePair<DateTime, string>> traceBuffer = new List<KeyValuePair<DateTime, string>>();
        private readonly string TraceFilePath = ConfigurationManager.AppSettings["TracePath"];

        public void AddTrace(string message)
        {
            var traceTime = DateTime.Now;

            lock (traceLock)
                traceBuffer.Add(new KeyValuePair<DateTime, string>(traceTime, message));
        }

        public void AddTraceIf(bool traceEnabled, string message)
        {
            if (traceEnabled == false) 
                return;

            var traceTime = DateTime.Now;

            lock (traceLock)
                traceBuffer.Add(new KeyValuePair<DateTime, string>(traceTime, message));
        }

        public KeyValuePair<DateTime, string> GetNextTrace()
        {
            bool tracePresent = true;
            lock (traceLock)
                tracePresent = traceBuffer.Any();

            if (tracePresent == false)
                return new KeyValuePair<DateTime, string>(DateTime.Now, "NULL");

            var tempTrace = new KeyValuePair<DateTime, string>();

            lock (traceLock)
            {
                tempTrace = traceBuffer.First();
                traceBuffer.Remove(tempTrace);
            }

            return tempTrace;
        }

        public void TraceHandler(string serviceName)
        {
            try
            {
                while (true)
                {
                    bool tracePresent = false;
                    lock (traceLock)
                        tracePresent = traceBuffer.Any();

                    if (tracePresent == false)
                        Thread.Sleep(10);

                    var trace = GetNextTrace();
                    if (trace.Value == "NULL")
                        continue;

                    var orgTime = trace.Key;

                    var currentTraceFolder = string.Format("{0}\\Trace_{1:yyyyMMdd}", TraceFilePath, orgTime);

                    if (Directory.Exists(currentTraceFolder) == false)
                        Directory.CreateDirectory(currentTraceFolder);

                    var strFileName = string.Format("{0}\\T_{1:00}_{2:00000}.trace", currentTraceFolder, orgTime.ToString("HH"), Thread.CurrentThread.ManagedThreadId);

                    string tmpStr = trace.Key.ToString("dd.MM.yyyy HH:mm:ss:fff") + " -> " + trace.Value;

                    using (StreamWriter sw = new StreamWriter(strFileName, true))
                    {
                        sw.WriteLine(tmpStr);
                    }
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(serviceName, "TRACE THREAD TERMINATING\n" + serviceName + " WILL RESTART\n" + ex, EventLogEntryType.Error);
            }
        }
    }
}