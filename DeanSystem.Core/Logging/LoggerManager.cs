using log4net;
using System;
using System.Reflection;

namespace DeanSystem.Core.Logging
{
    public class LoggerManager : ILoggerManager
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LoggerManager));

        public void LogInfo(string message)
        {
            string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] {message}";
            log.Info(formattedMessage);
            Console.WriteLine(formattedMessage); // Для наглядности в консоли
        }

        public void LogWarn(string message)
        {
            string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [WARN] {message}";
            log.Warn(formattedMessage);
            Console.WriteLine(formattedMessage);
        }

        public void LogDebug(string message)
        {
            string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [DEBUG] {message}";
            log.Debug(formattedMessage);
            Console.WriteLine(formattedMessage);
        }

        public void LogError(string message)
        {
            string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] {message}";
            log.Error(formattedMessage);
            Console.WriteLine(formattedMessage);
        }

        public void LogMethodCall(string methodName, string description = "")
        {
            string message = $"Вызов метода: {methodName}";
            if (!string.IsNullOrEmpty(description))
                message += $" | {description}";
            
            LogInfo(message);
        }
    }
}
