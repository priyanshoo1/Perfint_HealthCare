namespace ProductComponentManager.Core.Models;

/// <summary>
/// Represents the outcome of a business or data-access operation.
/// </summary>
public class OperationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public Exception? Exception { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.Now;

    public static OperationResult Ok(string message) => new()
    {
        Success = true,
        Message = message,
        Timestamp = DateTime.Now
    };

    public static OperationResult Fail(string message, Exception? ex = null) => new()
    {
        Success = false,
        Message = message,
        Exception = ex,
        Timestamp = DateTime.Now
    };
}
