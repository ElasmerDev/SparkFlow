// -----------------------------------------------------------------------------
// File: AccountWindowsService.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/Services/Windows/AccountWindowsService.cs
// Summary:
//   Implements the AccountWindowsService component.
//
// Responsibilities:
//   - Provide the implementation for AccountWindowsService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using SparkFlow.Agent.Contracts;
using SparkFlow.Client.ViewModels.Dialogs.Contents;
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Client.Views.Dialogs.Contents;
using SparkFlow.Client.Views.Windows.Accounts;
using SukiUI.Dialogs;
using IDialogService = SparkFlow.Client.Contracts.IDialogService;

namespace SparkFlow.Client.Desktop.Services.Windows;

public sealed class AccountWindowsService(
    Func<AccountHealthCheckDialogContentViewModel> healthCheckViewModelFactory,
    Func<AccountHealthCheckDialogContent> healthCheckDialogFactory,
    Func<AccountTasksWindow> tasksFactory,
    Func<AccountDashboardWindow> dashboardFactory,
    IAccountsSelector selector,
    ISukiDialogManager dialogManager,
    IDialogService dialogs) : IAccountWindowsService
{
    private readonly Func<AccountHealthCheckDialogContentViewModel> _healthCheckViewModelFactory = healthCheckViewModelFactory;
    private readonly Func<AccountHealthCheckDialogContent> _healthCheckDialogFactory = healthCheckDialogFactory;
    private readonly Func<AccountTasksWindow> _tasksFactory = tasksFactory;
    private readonly Func<AccountDashboardWindow> _dashboardFactory = dashboardFactory;
    private readonly IAccountsSelector _selector = selector;
    private readonly ISukiDialogManager _dialogManager = dialogManager;
    private readonly IDialogService _dialogs = dialogs;

    public void OpenHealthCheck(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
        {
            return;
        }

        var normalizedProfileId = profileId.Trim();

        try
        {
            _selector.Select(normalizedProfileId);
        }
        catch
        {
        }

        var viewModel = _healthCheckViewModelFactory();
        viewModel.BoundProfileId = normalizedProfileId;

        var content = _healthCheckDialogFactory();
        content.DataContext = viewModel;

        viewModel.RequestClose += () => _dialogManager.DismissDialog();

        _dialogManager.CreateDialog()
            .WithTitle("Health Check")
            .WithContent(content)
            .Dismiss().ByClickingBackground()
            .TryShow();
    }

    public void OpenTasks(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
        {
            return;
        }

        var window = _tasksFactory();
        BindProfile(window, profileId);
        ShowWithOwner(window);
    }

    public void OpenDashboard(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
        {
            return;
        }

        var window = _dashboardFactory();
        BindProfile(window, profileId);
        ShowWithOwner(window);
    }

    public void OpenGameInstall(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
        {
            return;
        }

        _ = _dialogs.ShowInfoAsync(
            "Game Info",
            $"Game install workflow is now routed through the migrated client shell for profile `{profileId}`.");
    }

    private static void BindProfile(Avalonia.Controls.Window window, string profileId)
    {
        if (window.DataContext is IProfileBoundWindowViewModel vm)
        {
            vm.ProfileId = profileId.Trim();
        }
    }

    private static void ShowWithOwner(Avalonia.Controls.Window window)
    {
        var owner = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (owner is not null)
        {
            window.Show(owner);
        }
        else
        {
            window.Show();
        }
    }
}
