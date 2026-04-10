// -----------------------------------------------------------------------------
// File: ClientLogEntryViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Logs/ClientLogEntryViewModel.cs
// Summary:
//   Defines the ClientLogLevel enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by ClientLogLevel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Avalonia.Media;

namespace SparkFlow.Client.ViewModels.Pages.Logs;

public enum ClientLogLevel
{
    Info,
    Warning,
    Error,
    Debug
}

public sealed class ClientLogEntryViewModel
{
    public required string Channel { get; init; }

    public required string TimestampText { get; init; }

    public required ClientLogLevel Level { get; init; }

    public required string RunId { get; init; }

    public required string ProfileId { get; init; }

    public required string Text { get; init; }

    public string LevelText => Level.ToString().ToUpperInvariant();

    public IBrush LevelBrush => Level switch
    {
        ClientLogLevel.Info => new SolidColorBrush(Color.Parse("#7DD3FC")),
        ClientLogLevel.Warning => new SolidColorBrush(Color.Parse("#FBBF24")),
        ClientLogLevel.Error => new SolidColorBrush(Color.Parse("#F87171")),
        ClientLogLevel.Debug => new SolidColorBrush(Color.Parse("#C4B5FD")),
        _ => new SolidColorBrush(Colors.White)
    };
}
