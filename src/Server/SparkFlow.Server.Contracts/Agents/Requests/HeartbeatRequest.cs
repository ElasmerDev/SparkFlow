// -----------------------------------------------------------------------------
// File: HeartbeatRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Agents/Requests/HeartbeatRequest.cs
// Summary:
//   Implements the HeartbeatRequest component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatRequest
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Agents.Requests;

public sealed class HeartbeatRequest
{
	public string WorkerAuthToken { get; set; } = string.Empty;
}
