// -----------------------------------------------------------------------------
// File: IGameModule.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/IGameModule.cs
// Summary:
//   Implements the IGameModule component.
//
// Responsibilities:
//   - Provide the implementation for IGameModule
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.GameContracts;

[Obsolete("Use IGameAutomationModule for new typed automation modules. This legacy interface is kept only for compatibility.")]
public interface IGameModule
{
    string Name { get; }

    Task<ModuleExecutionResult> ExecuteAsync(
        string taskName,
        IReadOnlyDictionary<string, string>? arguments,
        CancellationToken cancellationToken = default);
}
