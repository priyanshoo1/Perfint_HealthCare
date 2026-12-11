using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Core.Events;

public enum NotificationSeverity
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// Delegate invoked whenever a CRUD or sync operation finishes.
/// </summary>
public delegate void OperationCompletedHandler(OperationResult result);

/// <summary>
/// Delegate invoked to broadcast user-facing status notifications.
/// </summary>
public delegate void NotificationHandler(string message, NotificationSeverity severity);

/// <summary>
/// Event arguments for data refresh notifications (manual or 2-minute timer).
/// </summary>
public class DataRefreshedEventArgs : EventArgs
{
    public DateTime RefreshedAt { get; }
    public int ProductCount { get; }
    public bool IsAutomatic { get; }
    public string Source { get; }

    public DataRefreshedEventArgs(DateTime refreshedAt, int productCount, bool isAutomatic, string source = "SQL Server")
    {
        RefreshedAt = refreshedAt;
        ProductCount = productCount;
        IsAutomatic = isAutomatic;
        Source = source;
    }
}

/// <summary>
/// Central event/delegate bus coordinating notifications and refresh events across layers.
/// </summary>
public class AppNotificationBus
{
    public event EventHandler<DataRefreshedEventArgs>? DataRefreshed;
    public event OperationCompletedHandler? OperationCompleted;
    public event NotificationHandler? NotificationPublished;

    public void RaiseDataRefreshed(DateTime refreshedAt, int productCount, bool isAutomatic, string source = "SQL Server")
    {
        DataRefreshed?.Invoke(this, new DataRefreshedEventArgs(refreshedAt, productCount, isAutomatic, source));
    }

    public void RaiseOperationCompleted(OperationResult result)
    {
        OperationCompleted?.Invoke(result);
    }

    public void PublishNotification(string message, NotificationSeverity severity = NotificationSeverity.Info)
    {
        NotificationPublished?.Invoke(message, severity);
    }
}
