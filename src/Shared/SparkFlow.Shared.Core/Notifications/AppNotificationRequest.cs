// -----------------------------------------------------------------------------
// File: AppNotificationRequest.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Notifications/AppNotificationRequest.cs
// Summary:
//   Represents a normalized user-facing notification request in SparkFlow.
//
// Responsibilities:
//   - Carry the title, message, severity, and duration of a notification
//   - Provide a single request shape for all UI notification senders
//
// Notes:
//   - Duration is normalized by the renderer when needed
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Core.Notifications;

public sealed record AppNotificationRequest(
    string Title,
    string Message,
    AppNotificationSeverity Severity = AppNotificationSeverity.Information,
    int DurationMs = 4000);
