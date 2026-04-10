// -----------------------------------------------------------------------------
// File: LogsPageView.axaml.cs
// Path: ./src/Client/SparkFlow.Client.Views/Pages/LogsPageView.axaml.cs
// Summary:
//   Implements the LogsPageView component.
//
// Responsibilities:
//   - Provide the implementation for LogsPageView
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Avalonia.Controls;
using SparkFlow.Client.ViewModels.Pages.Logs;

namespace SparkFlow.Client.Views.Pages;

public partial class LogsPageView : UserControl
{
    private ListBox? _consoleList;
    private LogsPageViewModel? _viewModel;

    public LogsPageView()
    {
        InitializeComponent();

        _consoleList = this.FindControl<ListBox>("ConsoleList");

        DataContextChanged += (_, _) =>
        {
            if (_viewModel is not null)
            {
                _viewModel.RequestScrollToEnd -= HandleRequestScrollToEnd;
            }

            _viewModel = DataContext as LogsPageViewModel;

            if (_viewModel is not null)
            {
                _viewModel.RequestScrollToEnd += HandleRequestScrollToEnd;
            }
        };

        Unloaded += (_, _) =>
        {
            if (_viewModel is not null)
            {
                _viewModel.RequestScrollToEnd -= HandleRequestScrollToEnd;
            }
        };
    }

    private void HandleRequestScrollToEnd(object? sender, ClientLogEntryViewModel entry)
    {
        _consoleList?.ScrollIntoView(entry);
    }
}
