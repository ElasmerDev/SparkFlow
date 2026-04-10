// -----------------------------------------------------------------------------
// File: AccountHealthCheckDialogContentViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Dialogs/Contents/AccountHealthCheckDialogContentViewModel.cs
// Summary:
//   Hosts the full legacy-style health-check dialog content inside SparkFlow.
// -----------------------------------------------------------------------------
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Abstractions.Models;
using SparkFlow.Abstractions.Services.Health;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.External.Utilities.Notifications;
using SparkFlow.Infrastructure.Services.Health;
using System.Collections.ObjectModel;
using SparkFlow.Agent.Infrastructure.Services.Health;

namespace SparkFlow.Client.ViewModels.Dialogs.Contents;

public sealed class AccountHealthCheckDialogContentViewModel : ViewModelBase
{
    private readonly IHealthCheckService _healthService;
    private readonly HealthCheckRunner _runner;

    private CancellationTokenSource? _runCts;
    private string _boundProfileId = string.Empty;
    private NotificationType _statusNotifType = NotificationType.Info;
    private string _statusText = "Run health check to inspect the selected account.";
    private string _lastCheckedText = "Last checked: never";
    private bool _isBusy;

    public AccountHealthCheckDialogContentViewModel(
        IHealthCheckService healthService,
        HealthCheckRunner runner)
    {
        _healthService = healthService;
        _runner = runner;

        Rows = new ObservableCollection<UiHealthRow>();
        RebuildRows();

        RecheckCommand = new AsyncRelayCommand(RecheckAsync, CanRunCommands);
        FixFirstCommand = new AsyncRelayCommand(FixAllAsync, CanRunCommands);
        CloseCommand = new RelayCommand(() => RequestClose?.Invoke());
    }

    public string BoundProfileId
    {
        get => _boundProfileId;
        set
        {
            var normalized = value?.Trim() ?? string.Empty;
            if (!RaiseAndSetIfChanged(ref _boundProfileId, normalized))
            {
                return;
            }

            RecheckCommand.NotifyCanExecuteChanged();
            FixFirstCommand.NotifyCanExecuteChanged();

            if (string.IsNullOrWhiteSpace(normalized))
            {
                ResetStatus();
                ResetRows();
                return;
            }

            _ = ActivateAsync(normalized);
        }
    }

    public NotificationType StatusNotifType
    {
        get => _statusNotifType;
        private set => RaiseAndSetIfChanged(ref _statusNotifType, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => RaiseAndSetIfChanged(ref _statusText, value);
    }

    public string LastCheckedText
    {
        get => _lastCheckedText;
        private set => RaiseAndSetIfChanged(ref _lastCheckedText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (!RaiseAndSetIfChanged(ref _isBusy, value))
            {
                return;
            }

            RecheckCommand.NotifyCanExecuteChanged();
            FixFirstCommand.NotifyCanExecuteChanged();
        }
    }

    public ObservableCollection<UiHealthRow> Rows { get; }

    public IAsyncRelayCommand RecheckCommand { get; }

    public IAsyncRelayCommand FixFirstCommand { get; }

    public IRelayCommand CloseCommand { get; }

    public event Action? RequestClose;

    public void Deactivate()
    {
        _runCts?.Cancel();
    }

    private bool CanRunCommands()
        => !IsBusy && !string.IsNullOrWhiteSpace(BoundProfileId);

    private Task ActivateAsync(string profileId)
        => RunHealthCheckAsync(profileId);

    private Task RecheckAsync()
        => string.IsNullOrWhiteSpace(BoundProfileId)
            ? Task.CompletedTask
            : RunHealthCheckAsync(BoundProfileId);

    private async Task FixAllAsync()
    {
        if (string.IsNullOrWhiteSpace(BoundProfileId))
        {
            return;
        }

        CancelCurrentRun();

        IsBusy = true;
        StatusNotifType = NotificationType.Info;
        StatusText = "Applying automatic fixes...";

        string? fixMessage = null;

        try
        {
            var result = await _healthService
                .FixAllAutoAsync(BoundProfileId, CancellationToken.None)
                .ConfigureAwait(false);

            fixMessage = result.Message;

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                StatusNotifType = result.Success ? NotificationType.Success : NotificationType.Error;
                StatusText = fixMessage;
                LastCheckedText =
                    $"Last fix attempt: {DateTimeOffset.Now.ToLocalTime():yyyy-MM-dd HH:mm:ss} | Applied: {result.AppliedFixes} | Manual: {result.SkippedManual}";
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                StatusNotifType = NotificationType.Error;
                StatusText = $"Fix All failed: {ex.Message}";
            });
        }
        finally
        {
            await Dispatcher.UIThread.InvokeAsync(() => IsBusy = false);
        }

        await RunHealthCheckAsync(BoundProfileId, fixMessage).ConfigureAwait(false);
    }

    private async Task RunHealthCheckAsync(string profileId, string? prefixMessage = null)
    {
        if (string.IsNullOrWhiteSpace(profileId))
        {
            return;
        }

        CancelCurrentRun();
        _runCts = new CancellationTokenSource(TimeSpan.FromSeconds(45));

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            IsBusy = true;
            StatusNotifType = NotificationType.Info;
            StatusText = string.IsNullOrWhiteSpace(prefixMessage)
                ? "Running health check..."
                : prefixMessage;
            LastCheckedText = "Last checked: running...";
            ResetRows();
        });

        var progress = new Progress<(HealthCheckItemId id, HealthCheckItemState state, string message, HealthIssue? issue)>(update =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                var row = Rows.FirstOrDefault(x => x.Id == update.id);
                if (row is null)
                {
                    return;
                }

                row.State = update.state;
                row.Message = BuildRowMessage(update.message, update.issue);
            });
        });

        try
        {
            var report = await _healthService
                .RunLiveAsync(profileId, progress, _runCts.Token)
                .ConfigureAwait(false);

            await Dispatcher.UIThread.InvokeAsync(() => ApplyReport(report, prefixMessage));
        }
        catch (OperationCanceledException)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                StatusNotifType = NotificationType.Warning;
                StatusText = "Health check was canceled.";
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                StatusNotifType = NotificationType.Error;
                StatusText = $"Health check failed: {ex.Message}";
            });
        }
        finally
        {
            await Dispatcher.UIThread.InvokeAsync(() => IsBusy = false);
        }
    }

    private void ApplyReport(HealthReport report, string? prefixMessage)
    {
        StatusNotifType = report.Status switch
        {
            SparkFlow.Domain.Models.Pages.HealthStatus.Ok => NotificationType.Success,
            SparkFlow.Domain.Models.Pages.HealthStatus.Warning => NotificationType.Warning,
            SparkFlow.Domain.Models.Pages.HealthStatus.Error => NotificationType.Error,
            _ => NotificationType.Info
        };

        var baseMessage = report.Status switch
        {
            SparkFlow.Domain.Models.Pages.HealthStatus.Ok => "All visible health checks passed.",
            SparkFlow.Domain.Models.Pages.HealthStatus.Warning => $"{report.Issues.Count} issue(s) still need attention.",
            SparkFlow.Domain.Models.Pages.HealthStatus.Error => "Blocking health issues were found.",
            _ => "Health check finished."
        };

        StatusText = string.IsNullOrWhiteSpace(prefixMessage)
            ? baseMessage
            : $"{prefixMessage} {baseMessage}";

        LastCheckedText = $"Last checked: {report.CheckedAt.ToLocalTime():yyyy-MM-dd HH:mm:ss}";
    }

    private void RebuildRows()
    {
        Rows.Clear();

        foreach (var item in _runner.ItemsOrdered)
        {
            Rows.Add(UiHealthRow.Pending(item.Id, item.Title));
        }
    }

    private void ResetRows()
    {
        if (Rows.Count == 0)
        {
            RebuildRows();
            return;
        }

        foreach (var row in Rows)
        {
            row.Reset();
        }
    }

    private void ResetStatus()
    {
        StatusNotifType = NotificationType.Info;
        StatusText = "Run health check to inspect the selected account.";
        LastCheckedText = "Last checked: never";
    }

    private void CancelCurrentRun()
    {
        try
        {
            _runCts?.Cancel();
            _runCts?.Dispose();
        }
        catch
        {
        }
        finally
        {
            _runCts = null;
        }
    }

    private static string BuildRowMessage(string message, HealthIssue? issue)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            return message.Trim();
        }

        if (!string.IsNullOrWhiteSpace(issue?.Title))
        {
            return issue.Title.Trim();
        }

        return string.Empty;
    }
}
