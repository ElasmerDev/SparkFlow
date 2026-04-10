// -----------------------------------------------------------------------------
// File: DashboardSummary.cs
// Path: ./src/Admin/SparkFlow.Admin.Contracts/DashboardSummary.cs
// Summary:
//   Implements the DashboardSummary component.
//
// Responsibilities:
//   - Provide the implementation for DashboardSummary
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Admin.Contracts;

public sealed record DashboardSummary(int OnlineAgents, int ActiveSessions, int PendingAlerts);
