// -----------------------------------------------------------------------------
// File: AppNotificationSeverity.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Notifications/AppNotificationSeverity.cs
// Summary:
//   Defines the notification severity values used across SparkFlow UI hosts.
//
// Responsibilities:
//   - Provide a shared severity model for user-facing notifications
//   - Keep notification callers independent from specific UI frameworks
//
// Notes:
//   - Designed for client and admin desktop hosts
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Core.Notifications;

public enum AppNotificationSeverity
{
    Information,
    Success,
    Warning,
    Error
}
