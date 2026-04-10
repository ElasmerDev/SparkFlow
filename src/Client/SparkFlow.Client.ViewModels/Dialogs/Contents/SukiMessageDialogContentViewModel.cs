// -----------------------------------------------------------------------------
// File: SukiMessageDialogContentViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Dialogs/Contents/SukiMessageDialogContentViewModel.cs
// Summary:
//   Implements the SukiMessageDialogContentViewModel component.
//
// Responsibilities:
//   - Provide the implementation for SukiMessageDialogContentViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Client.Contracts;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Dialogs.Contents;

public sealed class SukiMessageDialogContentViewModel : ViewModelBase
{
    public SukiMessageDialogContentViewModel(
        string title,
        string body,
        string primaryText,
        string secondaryText,
        bool hasSecondary)
    {
        Title = title ?? string.Empty;
        Body = body ?? string.Empty;
        PrimaryText = string.IsNullOrWhiteSpace(primaryText) ? "OK" : primaryText;
        SecondaryText = secondaryText ?? string.Empty;
        HasSecondary = hasSecondary;

        PrimaryCommand = new RelayCommand(() =>
            RequestClose?.Invoke(new AppDialogResult
            {
                IsAccepted = true,
                IsCanceled = false,
                Value = "primary"
            }));

        SecondaryCommand = new RelayCommand(() =>
            RequestClose?.Invoke(new AppDialogResult
            {
                IsAccepted = false,
                IsCanceled = true,
                Value = "secondary"
            }));
    }

    public string Title { get; }

    public string Body { get; }

    public string PrimaryText { get; }

    public string SecondaryText { get; }

    public bool HasSecondary { get; }

    public IRelayCommand PrimaryCommand { get; }

    public IRelayCommand SecondaryCommand { get; }

    public event Action<AppDialogResult>? RequestClose;
}
