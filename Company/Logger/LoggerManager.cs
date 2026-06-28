
using NLog;
namespace Company.Logger
{
    public class LoggerManager : ILoggerManager
    {
        private static NLog.ILogger logger = LogManager.GetCurrentClassLogger();
        public void LogInfo(string message) => logger.Info(message);
        public void LogWarn(string message) => logger.Warn(message);
        public void LogDebug(string message) => logger.Debug(message);
        public void LogErr(string message) => logger.Error(message);
    }
}
