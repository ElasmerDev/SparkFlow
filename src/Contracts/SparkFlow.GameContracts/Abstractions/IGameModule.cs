// -----------------------------------------------------------------------------
// File: IGameModule.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Abstractions/IGameModule.cs
// Summary:
//   Defines the IGameModule contract.
//
// Responsibilities:
//   - Describe the contract exposed by IGameModule
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using SparkFlow.GameContracts;

namespace GameContracts.Abstractions;

[Obsolete("Use SparkFlow.GameContracts.IGameAutomationModule for new runtime integrations.")]
public interface IGameModule : IGameAutomationModule;
