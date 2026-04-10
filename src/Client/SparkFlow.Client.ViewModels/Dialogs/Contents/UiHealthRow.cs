// -----------------------------------------------------------------------------
// File: UiHealthRow.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Dialogs/Contents/UiHealthRow.cs
// Summary:
//   Lightweight row model for the account health-check dialog.
// -----------------------------------------------------------------------------
using SparkFlow.Abstractions.Models;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Dialogs.Contents;

public sealed class UiHealthRow : ViewModelBase
{
    private HealthCheckItemState _state;
    private string _message;

    private UiHealthRow(HealthCheckItemId id, string title, HealthCheckItemState state, string message)
    {
        Id = id;
        Title = title;
        _state = state;
        _message = message ?? string.Empty;
    }

    public HealthCheckItemId Id { get; }

    public string Title { get; }

    public HealthCheckItemState State
    {
        get => _state;
        set => RaiseAndSetIfChanged(ref _state, value);
    }

    public string Message
    {
        get => _message;
        set => RaiseAndSetIfChanged(ref _message, value ?? string.Empty);
    }

    public static UiHealthRow Pending(HealthCheckItemId id, string title)
        => new(id, title, HealthCheckItemState.Pending, string.Empty);

    public void Reset()
    {
        State = HealthCheckItemState.Pending;
        Message = string.Empty;
    }
}
