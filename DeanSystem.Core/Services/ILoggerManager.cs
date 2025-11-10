namespace DeanSystem.Core.Logging
{
    public interface ILoggerManager
    {
        void LogInfo(string message);
        void LogWarn(string message);
        void LogDebug(string message);
        void LogError(string message);
        void LogMethodCall(string methodName, string description = "");
    }
}
