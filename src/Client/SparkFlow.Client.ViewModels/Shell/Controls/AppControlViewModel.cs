// -----------------------------------------------------------------------------
// File: AppControlViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Shell/Controls/AppControlViewModel.cs
// Summary:
//   Implements the AppControlViewModel component.
//
// Responsibilities:
//   - Provide the implementation for AppControlViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using SettingsStore.Interfaces;
using SettingsStore.Models;
using SparkFlow.Agent.Contracts;
using SparkFlow.Shared.Core.Notifications;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.Domain.Models;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.Client.ViewModels.Shell.Controls;

public sealed class AppControlViewModel : ViewModelBase
{
    private readonly ISettingsAccessor _settings;
    private readonly IGlobalRunnerService? _runner;
    private readonly IAccountsSelector? _accounts;
    private readonly IAppNotificationService _notifications;

    private GlobalRunnerState _lastToastState = GlobalRunnerState.Idle;
    private bool _isRunning;
    private bool _isPaused;
    private bool _autoRestart;
    private bool _startVisible = true;
    private bool _pauseVisible;
    private bool _stopVisible;

    public AppControlViewModel(ISettingsAccessorAsync settingsAccessor)
        : this((ISettingsAccessor)settingsAccessor, NullAppNotificationService.Instance)
    {
    }

    private AppControlViewModel(
        ISettingsAccessor settingsAccessor,
        IAppNotificationService notifications)
    {
        _settings = settingsAccessor;
        _notifications = notifications ?? NullAppNotificationService.Instance;
        _autoRestart = _settings.Current.AutoRestartEnabled;

        StartCommand = new RelayCommand(Start, CanStart);
        PauseCommand = new RelayCommand(TogglePause, CanPause);
        StopCommand = new RelayCommand(Stop, CanStop);
    }

    public AppControlViewModel(
        IGlobalRunnerService runner,
        IAccountsSelector accounts,
        ISettingsAccessor settingsAccessor,
        IAppNotificationService notifications)
        : this(settingsAccessor, notifications)
    {
        _runner = runner;
        _accounts = accounts;

        ApplyRunnerState(_runner.State);
        _runner.StateChanged += RunnerStateChanged;
    }

    public IRelayCommand StartCommand { get; }

    public IRelayCommand PauseCommand { get; }

    public IRelayCommand StopCommand { get; }

    public bool AutoRestart
    {
        get => _autoRestart;
        set
        {
            if (!RaiseAndSetIfChanged(ref _autoRestart, value))
            {
                return;
            }

            if (_settings.Current is AppSettings appSettings)
            {
                appSettings.AutoRestartEnabled = value;
                _settings.Save();
            }

            QueueNotification(
                AppNotificationSeverity.Information,
                "Runner",
                value ? "Auto-Restart enabled." : "Auto-Restart disabled.",
                3500);
        }
    }

    public bool StartVisible
    {
        get => _startVisible;
        private set => RaiseAndSetIfChanged(ref _startVisible, value);
    }

    public bool PauseVisible
    {
        get => _pauseVisible;
        private set => RaiseAndSetIfChanged(ref _pauseVisible, value);
    }

    public bool StopVisible
    {
        get => _stopVisible;
        private set => RaiseAndSetIfChanged(ref _stopVisible, value);
    }

    public string PauseButtonText => _isPaused ? "Resume" : "Pause";

    private bool CanStart()
        => _runner is null
            ? !_isRunning
            : _runner.State is GlobalRunnerState.Idle or GlobalRunnerState.Faulted;

    private bool CanPause()
        => _runner is null
            ? _isRunning
            : _runner.State is GlobalRunnerState.Running or GlobalRunnerState.Paused;

    private bool CanStop()
        => _runner is null
            ? _isRunning
            : _runner.State is GlobalRunnerState.Running
                or GlobalRunnerState.Paused
                or GlobalRunnerState.Stopping;

    private async void Start()
    {
        if (_runner is null)
        {
            _isRunning = true;
            _isPaused = false;
            NotifyStateChanged();
            return;
        }

        try
        {
            var enabled = await _accounts!
                .GetEnabledOrderedAsync(CancellationToken.None)
                .ConfigureAwait(false);

            if (enabled.Count == 0)
            {
                QueueNotification(AppNotificationSeverity.Warning, "Runner", "No enabled accounts found.", 4500);
                MLogger.Instance.Warn(LogChannel.UI, "[Client] Start blocked: no enabled accounts.");
                return;
            }

            QueueNotification(AppNotificationSeverity.Information, "Runner", "Starting...", 3500);
            _ = _runner.StartAsync();
        }
        catch (Exception ex)
        {
            QueueNotification(AppNotificationSeverity.Error, "Runner", $"Start failed: {ex.Message}", 6000);
            MLogger.Instance.Exception(LogChannel.UI, ex, "[Client] Start failed");
        }
    }

    private void TogglePause()
    {
        if (_runner is null)
        {
            if (!_isRunning)
            {
                return;
            }

            _isPaused = !_isPaused;
            NotifyStateChanged();
            return;
        }

        try
        {
            if (_runner.State == GlobalRunnerState.Running)
            {
                _runner.Pause();
                QueueNotification(AppNotificationSeverity.Information, "Runner", "Paused.", 3500);
            }
            else if (_runner.State == GlobalRunnerState.Paused)
            {
                _runner.Resume();
                QueueNotification(AppNotificationSeverity.Information, "Runner", "Resumed.", 3500);
            }
        }
        catch (Exception ex)
        {
            QueueNotification(AppNotificationSeverity.Error, "Runner", $"Pause/Resume failed: {ex.Message}", 6000);
            MLogger.Instance.Exception(LogChannel.UI, ex, "[Client] Pause/Resume failed");
        }
    }

    private void Stop()
    {
        if (_runner is null)
        {
            _isRunning = false;
            _isPaused = false;
            NotifyStateChanged();
            return;
        }

        try
        {
            if (_runner.State == GlobalRunnerState.Stopping)
            {
                QueueNotification(AppNotificationSeverity.Warning, "Runner", "Already stopping...", 3500);
                return;
            }

            ApplyRunnerState(GlobalRunnerState.Stopping);
            QueueNotification(AppNotificationSeverity.Information, "Runner", "Stopping...", 3500);
            _ = _runner.StopAsync();
        }
        catch (Exception ex)
        {
            QueueNotification(AppNotificationSeverity.Error, "Runner", $"Stop failed: {ex.Message}", 6000);
            MLogger.Instance.Exception(LogChannel.UI, ex, "[Client] Stop failed");
        }
    }

    private void RunnerStateChanged(GlobalRunnerState state)
        => Dispatcher.UIThread.Post(() => ApplyRunnerState(state));

    private void ApplyRunnerState(GlobalRunnerState state)
    {
        _isRunning = state is GlobalRunnerState.Running
            or GlobalRunnerState.Paused
            or GlobalRunnerState.Stopping;

        _isPaused = state is GlobalRunnerState.Paused;

        if (state == GlobalRunnerState.Faulted)
        {
            _isRunning = false;
            _isPaused = false;
        }

        StartVisible = state is GlobalRunnerState.Idle or GlobalRunnerState.Faulted;
        PauseVisible = state is GlobalRunnerState.Running or GlobalRunnerState.Paused;
        StopVisible = state is GlobalRunnerState.Running
            or GlobalRunnerState.Paused
            or GlobalRunnerState.Stopping;

        NotifyStateChanged();
        RaiseStateToastIfNeeded(state);
    }

    private void RaiseStateToastIfNeeded(GlobalRunnerState state)
    {
        if (state == _lastToastState)
        {
            return;
        }

        _lastToastState = state;

        switch (state)
        {
            case GlobalRunnerState.Running:
                QueueNotification(AppNotificationSeverity.Success, "Runner", "Running.", 3000);
                break;
            case GlobalRunnerState.Paused:
                QueueNotification(AppNotificationSeverity.Information, "Runner", "Paused.", 3000);
                break;
            case GlobalRunnerState.Stopping:
                QueueNotification(AppNotificationSeverity.Warning, "Runner", "Stopping...", 3000);
                break;
            case GlobalRunnerState.Idle:
                QueueNotification(AppNotificationSeverity.Information, "Runner", "Idle.", 3000);
                break;
            case GlobalRunnerState.Faulted:
                QueueNotification(AppNotificationSeverity.Error, "Runner", "Faulted. Check logs for details.", 5000);
                break;
        }
    }

    private void QueueNotification(AppNotificationSeverity severity, string title, string message, int durationMs)
        => _notifications.Show(new AppNotificationRequest(title, message, severity, durationMs));

    private void NotifyStateChanged()
    {
        OnPropertyChanged(nameof(StartVisible));
        OnPropertyChanged(nameof(PauseVisible));
        OnPropertyChanged(nameof(StopVisible));
        OnPropertyChanged(nameof(PauseButtonText));
        StartCommand.NotifyCanExecuteChanged();
        PauseCommand.NotifyCanExecuteChanged();
        StopCommand.NotifyCanExecuteChanged();
    }
}
