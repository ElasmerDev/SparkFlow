// -----------------------------------------------------------------------------
// File: NotificationHub.cs
// Path: ./src/External/SparkFlow.External.Utilities/Notifications/NotificationHub.cs
// Summary:
//   Implements the NotificationHub component.
//
// Responsibilities:
//   - Provide the implementation for NotificationHub
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Utilities.Notifications;

public sealed class NotificationHub : INotificationHub
{
    public static NotificationHub Instance { get; } = new();

    private NotifyPosition _position = NotifyPosition.TopRight;
    private Action<NotificationItem, int>? _forwarder;

    public NotifyPosition Position
    {
        get => _position;
        set
        {
            if (_position == value) return;
            _position = value;
            PositionChanged?.Invoke(_position);
        }
    }

    public event Action<NotificationItem, int>? Notified;
    public event Action<NotifyPosition>? PositionChanged;

    private NotificationHub() { }

    public void SetForwarder(Action<NotificationItem, int>? forwarder)
        => _forwarder = forwarder;

    public void Show(string title, string message, NotificationType type = NotificationType.Info, int durationMs = 4000)
    {
        if (durationMs < 500) durationMs = 500;

        var item = new NotificationItem(title, message, type);
        var forwarder = _forwarder;

        if (forwarder is not null)
        {
            forwarder(item, durationMs);
            return;
        }

        Notified?.Invoke(item, durationMs);
    }
}
