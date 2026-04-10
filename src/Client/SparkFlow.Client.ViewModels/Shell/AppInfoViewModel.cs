// -----------------------------------------------------------------------------
// File: AppInfoViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Shell/AppInfoViewModel.cs
// Summary:
//   Implements the AppInfoViewModel component.
//
// Responsibilities:
//   - Provide the implementation for AppInfoViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Reflection;
using SparkFlow.Client.Contracts;

namespace SparkFlow.Client.ViewModels.Shell;

public sealed class AppInfoViewModel : ViewModelBase
{
    private readonly IAppInfoService? _appInfo;

    public AppInfoViewModel()
    {
    }

    public AppInfoViewModel(IAppInfoService appInfo)
    {
        _appInfo = appInfo;
    }

    public string AppTitle => _appInfo?.AppTitle ?? "SparkFlow Client";

    public string Version =>
        _appInfo?.Version
        ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)
        ?? "1.0.0";

    public string FooterText =>
        _appInfo is null
            ? "Client pages now run on the modern SparkFlow stack"
            : $"Copyright {DateTime.Now.Year} {_appInfo.CompanyTitle}. All rights reserved.";
}
