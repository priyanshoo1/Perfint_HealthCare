namespace ProductComponentManager.Core.Interfaces;

public interface ILoggerService
{
    string CurrentLogFilePath { get; }
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? exception = null);
}
