using System;
using System.Collections.Generic;

namespace Verisoft.Logger
{
    interface ILogger
    {
        void AddLog(LogMessage message);

        KeyValuePair<DateTime, object> GetNextLog();

        void LogHandler(string serviceName);
    }
}
