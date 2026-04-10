// -----------------------------------------------------------------------------
// File: MainWindowViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/MainWindowViewModel.cs
// Summary:
//   Implements the MainWindowViewModel component.
//
// Responsibilities:
//   - Provide the implementation for MainWindowViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using Material.Icons;
using SettingsStore;
using SettingsStore.Interfaces;
using SparkFlow.Client.ViewModels.Pages.Accounts;
using SparkFlow.Client.ViewModels.Pages.Home;
using SparkFlow.Client.ViewModels.Pages.Logs;
using SparkFlow.Client.ViewModels.Pages.Settings;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.Client.ViewModels.Shell.Controls;
using SukiUI.Dialogs;
using SukiUI.Toasts;

namespace SparkFlow.Client.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly HomePageViewModel _homePage;
    private readonly AccountsPageViewModel _accountsPage;
    private readonly LogsPageViewModel _logsPage;
    private readonly SettingsPageViewModel _settingsPage;
    private ShellNavigationItemViewModel? _activePage;
    private ViewModelBase? _currentPage;

    public MainWindowViewModel()
        : this(CreateFallbackSettingsAccessor())
    {
    }

    public MainWindowViewModel(ISettingsAccessorAsync settingsAccessor)
        : this(
            new AppInfoViewModel(),
            new AppControlViewModel(settingsAccessor),
            new HomePageViewModel(new AppInfoViewModel()),
            new AccountsPageViewModel(settingsAccessor),
            new LogsPageViewModel(),
            new SettingsPageViewModel(),
            new SukiToastManager(),
            new SukiDialogManager())
    {
    }

    public MainWindowViewModel(
        AppInfoViewModel appInfo,
        AppControlViewModel appControl,
        HomePageViewModel homePage,
        AccountsPageViewModel accountsPage,
        LogsPageViewModel logsPage,
        SettingsPageViewModel settingsPage,
        ISukiToastManager toastManager,
        ISukiDialogManager dialogManager)
    {
        AppInfo = appInfo;
        AppControl = appControl;
        ToastManager = toastManager;
        DialogManager = dialogManager;

        _homePage = homePage;
        _accountsPage = accountsPage;
        _logsPage = logsPage;
        _settingsPage = settingsPage;

        Pages = new List<ShellNavigationItemViewModel>
        {
            new("Home", "Control center and readiness overview.", MaterialIconKind.Home, _homePage),
            new("Accounts", "Profiles, health, and routing lanes.", MaterialIconKind.Account, _accountsPage),
            new("Logs", "Readable event streams instead of noise.", MaterialIconKind.ClipboardText, _logsPage),
            new("Settings", "Local preferences, paths, and devices.", MaterialIconKind.Cog, _settingsPage)
        };

        ActivePage = Pages[0];
    }

    public string Title => AppInfo.AppTitle;

    public AppInfoViewModel AppInfo { get; }

    public AppControlViewModel AppControl { get; }

    public ISukiToastManager ToastManager { get; }

    public ISukiDialogManager DialogManager { get; }

    public IReadOnlyList<ShellNavigationItemViewModel> Pages { get; }

    public ShellNavigationItemViewModel? ActivePage
    {
        get => _activePage;
        set
        {
            if (!SetProperty(ref _activePage, value) || value is null)
            {
                return;
            }

            NavigateTo(value.Page);
        }
    }

    public ViewModelBase? CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    private void NavigateTo(ViewModelBase page)
    {
        if (ReferenceEquals(CurrentPage, page))
        {
            return;
        }

        if (CurrentPage is IActivatable previous)
        {
            previous.OnExit();
        }

        CurrentPage = page;

        if (CurrentPage is IActivatable current)
        {
            current.OnEnter();
        }
    }

    private static ISettingsAccessorAsync CreateFallbackSettingsAccessor()
    => SettingsAccessorFactory.CreateInMemory();
}
