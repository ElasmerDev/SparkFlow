// -----------------------------------------------------------------------------
// File: INotificationHub.cs
// Path: ./src/External/SparkFlow.External.Utilities/Notifications/INotificationHub.cs
// Summary:
//   Defines the INotificationHub contract.
//
// Responsibilities:
//   - Describe the contract exposed by INotificationHub
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Utilities.Notifications;

public interface INotificationHub
{
    NotifyPosition Position { get; set; }

    event Action<NotificationItem, int>? Notified;
    event Action<NotifyPosition>? PositionChanged;

    void Show(string title, string message,
        NotificationType type = NotificationType.Info,
        int durationMs = 4000);
}