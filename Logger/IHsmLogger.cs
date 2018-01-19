using System;
using System.Collections.Generic;

namespace Verisoft.Logger
{
    interface IHsmLogger
    {
        void AddHsmLog(string message);
        void AddHsmLogIf(bool HsmLogEnabled, string message);
        KeyValuePair<DateTime, string> GetNextHSMLog();
        void HsmLogHandler(string serviceName);
    }
}