// -----------------------------------------------------------------------------
// File: SukiDialogService.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/Services/Dialogs/SukiDialogService.cs
// Summary:
//   Implements the SukiDialogService component.
//
// Responsibilities:
//   - Provide the implementation for SukiDialogService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.Client.Contracts;
using SparkFlow.Client.ViewModels.Dialogs.Contents;
using SparkFlow.Client.Views.Dialogs.Contents;
using SukiUI.Dialogs;
using AppDialogKind = SparkFlow.Client.Contracts.AppDialogKind;
using AppDialogRequest = SparkFlow.Client.Contracts.AppDialogRequest;
using AppDialogResult = SparkFlow.Client.Contracts.AppDialogResult;

namespace SparkFlow.Client.Desktop.Services.Dialogs;

public sealed class SukiDialogService : IDialogService
{
    private readonly ISukiDialogManager _dialogManager;

    public SukiDialogService(ISukiDialogManager dialogManager)
    {
        _dialogManager = dialogManager;
    }

    public Task<AppDialogResult> ShowAsync(AppDialogRequest request)
    {
        var (primary, secondary, hasSecondary, headerTitle) = request.Kind switch
        {
            AppDialogKind.Confirm => (request.YesText ?? "Yes", request.NoText ?? "No", true, "Confirm"),
            AppDialogKind.Warning => ("OK", string.Empty, false, "Warning"),
            _ => ("OK", string.Empty, false, "Information")
        };

        return ShowMessageAsync(
            string.IsNullOrWhiteSpace(request.Title) ? headerTitle : request.Title,
            request.Title ?? string.Empty,
            request.Body ?? string.Empty,
            primary,
            secondary,
            hasSecondary);
    }

    public Task<AppDialogResult> ShowWarningAsync(string title, string body)
        => ShowAsync(new AppDialogRequest { Kind = AppDialogKind.Warning, Title = title, Body = body });

    public Task<AppDialogResult> ShowInfoAsync(string title, string body)
        => ShowAsync(new AppDialogRequest { Kind = AppDialogKind.Info, Title = title, Body = body });

    public Task<AppDialogResult> ShowConfirmAsync(string title, string body, string yesText = "Yes", string noText = "No")
        => ShowAsync(new AppDialogRequest
        {
            Kind = AppDialogKind.Confirm,
            Title = title,
            Body = body,
            YesText = yesText,
            NoText = noText
        });

    private Task<AppDialogResult> ShowMessageAsync(
        string dialogTitle,
        string contentTitle,
        string body,
        string primaryText,
        string secondaryText,
        bool hasSecondary)
    {
        var tcs = new TaskCompletionSource<AppDialogResult>();

        var vm = new SukiMessageDialogContentViewModel(
            contentTitle,
            body,
            primaryText,
            secondaryText,
            hasSecondary);

        var content = new SukiMessageDialogContent
        {
            DataContext = vm
        };

        vm.RequestClose += result =>
        {
            _dialogManager.DismissDialog();
            tcs.TrySetResult(result);
        };

        _dialogManager.CreateDialog()
            .WithTitle(dialogTitle)
            .WithContent(content)
            .TryShow();

        return tcs.Task;
    }
}
