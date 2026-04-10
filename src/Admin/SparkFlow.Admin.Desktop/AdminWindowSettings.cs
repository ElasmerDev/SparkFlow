// -----------------------------------------------------------------------------
// File: AdminWindowSettings.cs
// Path: ./src/Admin/SparkFlow.Admin.Desktop/AdminWindowSettings.cs
// Summary:
//   Defines persisted desktop shell settings for the admin application.
//
// Responsibilities:
//   - Store the admin window size
//   - Store whether the admin window should reopen maximized
//   - Keep the admin shell state isolated from the richer client settings model
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Admin.Desktop;

public sealed class AdminWindowSettings
{
    public int Width { get; set; } = 1200;

    public int Height { get; set; } = 720;

    public bool WindowMaximized { get; set; }
}
