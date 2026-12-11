using ProductComponentManager.Core.Interfaces;

namespace ProductComponentManager.Core.Services;

/// <summary>
/// Thread-safe file logger writing daily log files and invoking an optional delegate observer.
/// </summary>
public class FileLoggerService : ILoggerService
{
    private readonly string _logDirectory;
    private readonly object _lock = new();
    private readonly Action<string>? _onLogWritten;

    public FileLoggerService(string? logDirectory = null, Action<string>? onLogWritten = null)
    {
        _logDirectory = string.IsNullOrWhiteSpace(logDirectory)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ProductComponentManager",
                "Logs")
            : logDirectory;
        _onLogWritten = onLogWritten;

        Directory.CreateDirectory(_logDirectory);
    }

    public string CurrentLogFilePath =>
        Path.Combine(_logDirectory, $"app_{DateTime.Now:yyyyMMdd}.log");

    public void LogInfo(string message) => WriteEntry("INFO", message, null);

    public void LogWarning(string message) => WriteEntry("WARN", message, null);

    public void LogError(string message, Exception? exception = null) => WriteEntry("ERROR", message, exception);

    private void WriteEntry(string level, string message, Exception? exception)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var entry = $"[{timestamp}] [{level}] {message}";
        if (exception != null)
        {
            entry += $"{Environment.NewLine}    Exception: {exception.GetType().Name}: {exception.Message}";
            if (!string.IsNullOrWhiteSpace(exception.StackTrace))
            {
                entry += $"{Environment.NewLine}    StackTrace: {exception.StackTrace}";
            }
        }

        lock (_lock)
        {
            try
            {
                Directory.CreateDirectory(_logDirectory);
                File.AppendAllText(CurrentLogFilePath, entry + Environment.NewLine);
            }
            catch
            {
                // Avoid crashing the application if the log file is temporarily locked.
            }
        }

        _onLogWritten?.Invoke(entry);
    }
}
