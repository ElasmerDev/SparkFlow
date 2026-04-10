// -----------------------------------------------------------------------------
// File: IActivatable.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Shell/IActivatable.cs
// Summary:
//   Defines the IActivatable contract.
//
// Responsibilities:
//   - Describe the contract exposed by IActivatable
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Client.ViewModels.Shell;

public interface IActivatable
{
    void OnEnter();

    void OnExit();
}
