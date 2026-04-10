// -----------------------------------------------------------------------------
// File: IAccountWindowsService.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Services/Windows/IAccountWindowsService.cs
// Summary:
//   Defines the IAccountWindowsService contract.
//
// Responsibilities:
//   - Describe the contract exposed by IAccountWindowsService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Client.ViewModels.Services.Windows;

public interface IAccountWindowsService
{
    void OpenHealthCheck(string profileId);
    void OpenTasks(string profileId);
    void OpenDashboard(string profileId);
    void OpenGameInstall(string profileId);
}
