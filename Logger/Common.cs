namespace Verisoft.Logger
{
    public enum LogType
    {
        Global,
        Task
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Exception
    }

    public class LogMessage
    {
        public string Message { get; set; }
        public LogType Type { get; set; }
        public LogLevel Level { get; set; }
    }
}
