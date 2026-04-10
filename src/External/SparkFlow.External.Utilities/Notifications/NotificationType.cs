// -----------------------------------------------------------------------------
// File: NotificationType.cs
// Path: ./src/External/SparkFlow.External.Utilities/Notifications/NotificationType.cs
// Summary:
//   Defines the NotificationType enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by NotificationType
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Notifications;

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error
}