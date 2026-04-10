// -----------------------------------------------------------------------------
// File: ProfileItemViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Accounts/ProfileItemViewModel.cs
// Summary:
//   Implements the ProfileItemViewModel component.
//
// Responsibilities:
//   - Provide the implementation for ProfileItemViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Agent.Contracts;
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.Client.ViewModels.Pages.Accounts;

public sealed class ProfileItemViewModel : ViewModelBase
{
    private readonly IProfilesStore? _store;
    private readonly IAccountWindowsService? _windows;
    private readonly AccountProfile? _model;
    private readonly Action<ProfileItemViewModel>? _deleteAction;

    private readonly string _id = string.Empty;
    private readonly string _name = string.Empty;
    private readonly string _emulatorDisplayName = "Emulator";
    private string _instanceName = string.Empty;
    private string _lastActiveText = string.Empty;
    private bool _active;
    private bool _isInstalling;

    public ProfileItemViewModel(
        string id,
        string name,
        string instanceName,
        string emulatorDisplayName,
        string lastActiveText,
        bool active,
        Action<ProfileItemViewModel>? deleteAction)
    {
        _id = id;
        _name = name;
        _emulatorDisplayName = NormalizeEmulatorDisplayName(emulatorDisplayName);
        _instanceName = instanceName;
        _lastActiveText = lastActiveText;
        _active = active;
        _deleteAction = deleteAction;
        BaseInstanceLabel = instanceName;

        OpenHealthCheckCommand = new RelayCommand(() => LastActiveText = "Health review completed a moment ago");
        InstallGameCommand = new AsyncRelayCommand(() =>
        {
            LastActiveText = "Game package state inspected";
            return Task.CompletedTask;
        });
        OpenTasksCommand = new RelayCommand(() => LastActiveText = "Task board opened for this account");
        OpenDashboardCommand = new RelayCommand(() =>
        {
            Active = true;
            LastActiveText = "Dashboard checked and account brought online";
        });
        DeleteCommand = new RelayCommand(() => _deleteAction?.Invoke(this));
    }

    public ProfileItemViewModel(
        IProfilesStore store,
        IAccountWindowsService windows,
        AccountProfile model,
        string instanceName,
        string emulatorDisplayName)
    {
        _store = store;
        _windows = windows;
        _model = model;
        BaseInstanceLabel = instanceName;
        _emulatorDisplayName = NormalizeEmulatorDisplayName(emulatorDisplayName);
        _instanceName = $"{BaseInstanceLabel} | (Checking...)";

        DeleteCommand = new RelayCommand(() => DeleteRequested?.Invoke(this));
        OpenHealthCheckCommand = new RelayCommand(OpenHealthCheck);
        OpenTasksCommand = new RelayCommand(OpenTasks);
        OpenDashboardCommand = new RelayCommand(OpenDashboard);
        InstallGameCommand = new AsyncRelayCommand(InstallGameAsync, CanInstallGame);
    }

    public string BaseInstanceLabel { get; }

    public AccountProfile? Model => _model;

    public string Id => _model?.Id ?? _id;

    public string Name => _model?.Name ?? _name;

    public string DisplayTitle =>
        string.IsNullOrWhiteSpace(BaseInstanceLabel) ? Name : BaseInstanceLabel;

    public string DisplaySubtitle => $"{Name} | {_emulatorDisplayName}";

    public string? InstanceId => _model?.InstanceId;

    public string? AdbSerial => _model?.AdbSerial;

    public string InstanceName
    {
        get => _instanceName;
        set => RaiseAndSetIfChanged(ref _instanceName, value);
    }

    public string LastActiveText
    {
        get => _model is null
            ? _lastActiveText
            : _model.LastRun is null
                ? "Last Active: Never"
                : $"Last Active: {_model.LastRun.Value:yyyy-MM-dd HH:mm:ss}";
        set
        {
            if (_model is null)
            {
                RaiseAndSetIfChanged(ref _lastActiveText, value);
            }
        }
    }

    public bool Active
    {
        get => _model?.Active ?? _active;
        set
        {
            if (_model is null)
            {
                RaiseAndSetIfChanged(ref _active, value);
                return;
            }

            if (_model.Active == value)
            {
                return;
            }

            _model.Active = value;
            RaisePropertyChanged();
            InstallGameCommand.NotifyCanExecuteChanged();

            MLogger.Instance.Info(
                LogChannel.UI,
                $"[Accounts] Active -> {value} | Name='{Name}' | ProfileId={Id} | InstanceId={InstanceId ?? "null"} | AdbSerial={AdbSerial ?? "null"}");

            _ = PersistAsync();
        }
    }

    public IRelayCommand OpenHealthCheckCommand { get; }

    public IRelayCommand OpenTasksCommand { get; }

    public IRelayCommand OpenDashboardCommand { get; }

    public IAsyncRelayCommand InstallGameCommand { get; }

    public IRelayCommand DeleteCommand { get; }

    public event Action<ProfileItemViewModel>? DeleteRequested;

    public void UpdateConnectionStatus(bool isOnline, string? serial)
    {
        serial = string.IsNullOrWhiteSpace(serial) ? null : serial.Trim();
        var status = isOnline ? "ONLINE" : "OFFLINE";
        var serialText = serial is null ? "No Serial" : serial;

        InstanceName = $"{BaseInstanceLabel} | {status} | {serialText}";
    }

    private Task PersistAsync()
        => _store is null || _model is null
            ? Task.CompletedTask
            : _store.SaveAsync(_model, CancellationToken.None);

    private void OpenHealthCheck()
    {
        MLogger.Instance.Info(LogChannel.UI, $"[Accounts] Open HealthCheck | ProfileId={Id}");
        _windows?.OpenHealthCheck(Id);
    }

    private void OpenTasks()
    {
        MLogger.Instance.Info(LogChannel.UI, $"[Accounts] Open Tasks | ProfileId={Id}");
        _windows?.OpenTasks(Id);
    }

    private void OpenDashboard()
    {
        MLogger.Instance.Info(LogChannel.UI, $"[Accounts] Open Dashboard | ProfileId={Id}");
        _windows?.OpenDashboard(Id);
    }

    private static string NormalizeEmulatorDisplayName(string? emulatorDisplayName)
    {
        if (string.IsNullOrWhiteSpace(emulatorDisplayName))
        {
            return "Emulator";
        }

        return emulatorDisplayName.Trim();
    }

    private bool CanInstallGame()
    {
        if (_model is null)
        {
            return true;
        }

        if (_isInstalling)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(Id))
        {
            return false;
        }

        return !string.IsNullOrWhiteSpace(InstanceId) || !string.IsNullOrWhiteSpace(AdbSerial);
    }

    private Task InstallGameAsync()
    {
        if (_model is null)
        {
            LastActiveText = "Game package state inspected";
            return Task.CompletedTask;
        }

        if (!CanInstallGame())
        {
            MLogger.Instance.Warn(LogChannel.UI, $"[Accounts] Open GameInstall blocked | ProfileId={Id}");
            return Task.CompletedTask;
        }

        try
        {
            _isInstalling = true;
            InstallGameCommand.NotifyCanExecuteChanged();
            _windows?.OpenGameInstall(Id);
        }
        finally
        {
            _isInstalling = false;
            InstallGameCommand.NotifyCanExecuteChanged();
        }

        return Task.CompletedTask;
    }
}
