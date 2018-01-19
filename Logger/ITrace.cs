using System;
using System.Collections.Generic;

namespace Verisoft.Logger
{
    interface ITrace
    {
        void AddTrace(string message);
        void AddTraceIf(bool traceEnabled, string message);

        KeyValuePair<DateTime, string> GetNextTrace();

        void TraceHandler(string serviceName);
    }
}