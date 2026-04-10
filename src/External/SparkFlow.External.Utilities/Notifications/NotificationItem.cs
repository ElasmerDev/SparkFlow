// -----------------------------------------------------------------------------
// File: NotificationItem.cs
// Path: ./src/External/SparkFlow.External.Utilities/Notifications/NotificationItem.cs
// Summary:
//   Implements the NotificationItem component.
//
// Responsibilities:
//   - Provide the implementation for NotificationItem
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Utilities.Notifications;

public sealed class NotificationItem
{
    public Guid Id { get; } = Guid.NewGuid();

    public string Title { get; }
    public string Message { get; }
    public NotificationType Type { get; }

    public long TimestampUnixMs { get; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public NotificationItem(string title, string message, NotificationType type)
    {
        Title = title;
        Message = message;
        Type = type;
    }
}