// -----------------------------------------------------------------------------
// File: NotifyPosition.cs
// Path: ./src/External/SparkFlow.External.Utilities/Notifications/NotifyPosition.cs
// Summary:
//   Defines the NotifyPosition enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by NotifyPosition
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Notifications;

public enum NotifyPosition
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
    TopCenter,
    BottomCenter
}