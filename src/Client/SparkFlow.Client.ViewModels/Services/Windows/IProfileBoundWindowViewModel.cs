// -----------------------------------------------------------------------------
// File: IProfileBoundWindowViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Services/Windows/IProfileBoundWindowViewModel.cs
// Summary:
//   Defines the IProfileBoundWindowViewModel contract.
//
// Responsibilities:
//   - Describe the contract exposed by IProfileBoundWindowViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Client.ViewModels.Services.Windows;

public interface IProfileBoundWindowViewModel
{
    string ProfileId { get; set; }
}
