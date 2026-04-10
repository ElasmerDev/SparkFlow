// -----------------------------------------------------------------------------
// File: AgentCommand.cs
// Path: ./src/Agent/SparkFlow.Agent.Contracts/AgentCommand.cs
// Summary:
//   Implements the AgentCommand component.
//
// Responsibilities:
//   - Provide the implementation for AgentCommand
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;

namespace SparkFlow.Agent.Contracts;

public sealed record AgentCommand(string Name, IReadOnlyDictionary<string, string>? Arguments = null);
