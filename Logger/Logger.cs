using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Verisoft.Logger
{
    public class Logger : ILogger
    {
        internal object logLock = new object();
        internal List<KeyValuePair<DateTime, object>> logBuffer = new List<KeyValuePair<DateTime, object>>();
        private readonly string TraceFilePath = ConfigurationManager.AppSettings["LoggerPath"];

        public void AddLog(LogMessage message)
        {
            var traceTime = DateTime.Now;

            lock (logLock)
                logBuffer.Add(new KeyValuePair<DateTime, object>(traceTime, message));
        }

        public KeyValuePair<DateTime, object> GetNextLog()
        {
            bool logPresent = true;
            lock (logLock)
                logPresent = logBuffer.Any();

            if (logPresent == false)
                return new KeyValuePair<DateTime, object>(DateTime.Now, null);

            var tempLog = new KeyValuePair<DateTime, object>();

            lock (logLock)
            {
                tempLog = logBuffer.First();
                logBuffer.Remove(tempLog);
            }

            return tempLog;
        }

        public void LogHandler(string serviceName)
        {
            try
            {
                while (true)
                {
                    bool logPresent = false;
                    lock (logLock)
                        logPresent = logBuffer.Any();

                    if (logPresent == false)
                        Thread.Sleep(10);

                    var logEntry = GetNextLog();
                    if (logEntry.Value == null)
                        continue;

                    var orgTime = logEntry.Key;

                    var currentLogFolder = string.Format("{0}\\Log_{1:yyyyMMdd}", TraceFilePath, orgTime);

                    if (Directory.Exists(currentLogFolder) == false)
                        Directory.CreateDirectory(currentLogFolder);

                    var log = (LogMessage)logEntry.Value;

                    string strFileName;
                    switch (log.Type)
                    {
                        case LogType.Global:
                            strFileName = string.Format("{0}\\G_{1:00}_{2:00000}.log", currentLogFolder, orgTime.ToString("HH"), Thread.CurrentThread.ManagedThreadId);
                            break;

                        case LogType.Task:
                            strFileName = string.Format("{0}\\S_{1:00}_{2:00000}.log", currentLogFolder, orgTime.ToString("HH"), Thread.CurrentThread.ManagedThreadId);
                            break;
                        default:
                            strFileName = string.Format("{0}\\O_{1:00}_{2:00000}.log", currentLogFolder, orgTime.ToString("HH"), Thread.CurrentThread.ManagedThreadId);
                            break;
                    }

                    string tmpStr = logEntry.Key.ToString("dd.MM.yyyy HH:mm:ss:fff") + " -> " + "Level: " + log.Level + " -> " + log.Message;
                    using (StreamWriter sw = new StreamWriter(strFileName, true))
                    {
                        sw.WriteLine(tmpStr);
                    }

                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(serviceName, "LOGGER THREAD TERMINATING\n" + serviceName + " WILL RESTART\n" + ex, EventLogEntryType.Error);
            }
        }
    }
}