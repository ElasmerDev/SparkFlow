// -----------------------------------------------------------------------------
// File: Agent.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Agents/Agent.cs
// Summary:
//   Implements the Agent component.
//
// Responsibilities:
//   - Provide the implementation for Agent
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using SparkFlow.Server.Domain.Enums;

namespace SparkFlow.Server.Domain.Agents;

public class Agent
{
	public Guid AgentId { get; private set; }

	public string InstallationId { get; private set; } = string.Empty;

	public string MachineFingerprint { get; private set; } = string.Empty;

	public string ProtocolVersion { get; private set; } = string.Empty;

	public string? AgentAuthTokenHash { get; private set; }

	public string DisplayName { get; private set; } = string.Empty;

	public string HostName { get; private set; } = string.Empty;

	public DateTimeOffset CreatedAt { get; private set; }

	public DateTimeOffset LastSeen { get; private set; }

	public bool IsOnline { get; private set; }

	public AgentAdminState AdminState { get; private set; }

	public AgentTrustState TrustState { get; private set; }

	public AgentRuntimeState RuntimeState { get; private set; }

	private Agent()
	{
	}

	public Agent(string installationId, string machineFingerprint, string protocolVersion, string displayName, string hostName, DateTimeOffset createdAtUtc, DateTimeOffset lastSeenUtc)
	{
		if (string.IsNullOrWhiteSpace(installationId))
		{
			throw new ArgumentException("InstallationId is required.", "installationId");
		}
		if (string.IsNullOrWhiteSpace(machineFingerprint))
		{
			throw new ArgumentException("MachineFingerprint is required.", "machineFingerprint");
		}
		if (string.IsNullOrWhiteSpace(protocolVersion))
		{
			throw new ArgumentException("ProtocolVersion is required.", "protocolVersion");
		}
		AgentId = Guid.NewGuid();
		InstallationId = installationId;
		MachineFingerprint = machineFingerprint;
		ProtocolVersion = protocolVersion;
		DisplayName = (string.IsNullOrWhiteSpace(displayName) ? installationId : displayName);
		HostName = (string.IsNullOrWhiteSpace(hostName) ? DisplayName : hostName);
		CreatedAt = createdAtUtc;
		LastSeen = lastSeenUtc;
		IsOnline = true;
		AdminState = AgentAdminState.Active;
		TrustState = AgentTrustState.Trusted;
		RuntimeState = AgentRuntimeState.Online;
	}

	public void RefreshRegistration(string machineFingerprint, string protocolVersion, string displayName, string hostName, DateTimeOffset utcNow)
	{
		if (string.IsNullOrWhiteSpace(machineFingerprint))
		{
			throw new ArgumentException("MachineFingerprint is required.", "machineFingerprint");
		}
		if (string.IsNullOrWhiteSpace(protocolVersion))
		{
			throw new ArgumentException("ProtocolVersion is required.", "protocolVersion");
		}
		MachineFingerprint = machineFingerprint;
		ProtocolVersion = protocolVersion;
		DisplayName = (string.IsNullOrWhiteSpace(displayName) ? DisplayName : displayName);
		HostName = (string.IsNullOrWhiteSpace(hostName) ? HostName : hostName);
		LastSeen = utcNow;
		if (AdminState == AgentAdminState.Active && TrustState == AgentTrustState.Trusted)
		{
			IsOnline = true;
			RuntimeState = AgentRuntimeState.Online;
		}
	}

	public void SetAgentAuthTokenHash(string agentAuthTokenHash)
	{
		if (string.IsNullOrWhiteSpace(agentAuthTokenHash))
		{
			throw new ArgumentException("AgentAuthTokenHash is required.", "agentAuthTokenHash");
		}
		AgentAuthTokenHash = agentAuthTokenHash;
	}

	public bool HasRuntimeCredential()
	{
		return !string.IsNullOrWhiteSpace(AgentAuthTokenHash);
	}

	public void MarkAlive(DateTimeOffset utcNow)
	{
		if (!CanAcceptHeartbeat(out string _))
		{
			throw new InvalidOperationException("Cannot mark a non-runnable agent as alive.");
		}
		LastSeen = utcNow;
		IsOnline = true;
		RuntimeState = AgentRuntimeState.Online;
	}

	public bool CanAcceptHeartbeat(out string? reasonCode)
	{
		if (!HasRuntimeCredential())
		{
			reasonCode = "agent_missing_runtime_credential";
			return false;
		}
		if (AdminState == AgentAdminState.PendingApproval)
		{
			reasonCode = "agent_pending_approval";
			return false;
		}
		if (AdminState == AgentAdminState.Disabled)
		{
			reasonCode = "agent_disabled";
			return false;
		}
		if (AdminState == AgentAdminState.Revoked)
		{
			reasonCode = "agent_revoked";
			return false;
		}
		if (TrustState == AgentTrustState.ProtocolMismatch)
		{
			reasonCode = "protocol_mismatch";
			return false;
		}
		AgentTrustState trustState = TrustState;
		if ((trustState == AgentTrustState.SuspiciousClone || trustState == AgentTrustState.Revoked) ? true : false)
		{
			reasonCode = "agent_untrusted";
			return false;
		}
		reasonCode = null;
		return true;
	}

	public void SetAdminState(AgentAdminState adminState)
	{
		AdminState = adminState;
		switch (adminState)
		{
		case AgentAdminState.Active:
			if (TrustState == AgentTrustState.Trusted)
			{
				RuntimeState = AgentRuntimeState.Idle;
			}
			break;
		case AgentAdminState.PendingApproval:
			IsOnline = false;
			RuntimeState = AgentRuntimeState.Unhealthy;
			break;
		case AgentAdminState.Disabled:
		case AgentAdminState.Revoked:
			IsOnline = false;
			RuntimeState = AgentRuntimeState.Offline;
			break;
		}
	}

	public void SetTrustState(AgentTrustState trustState)
	{
		TrustState = trustState;
		if (trustState != AgentTrustState.Trusted)
		{
			IsOnline = false;
			RuntimeState = AgentRuntimeState.Unhealthy;
		}
		else if (AdminState == AgentAdminState.Active)
		{
			RuntimeState = AgentRuntimeState.Idle;
		}
	}

	public bool IsAvailableAt(DateTimeOffset utcNow, TimeSpan timeout)
	{
		return CanParticipateInScheduling() && utcNow - LastSeen <= timeout;
	}

	public bool CanParticipateInScheduling()
	{
		bool flag = AdminState == AgentAdminState.Active && TrustState == AgentTrustState.Trusted;
		bool flag2 = flag;
		if (flag2)
		{
			AgentRuntimeState runtimeState = RuntimeState;
			bool flag3 = (uint)(runtimeState - 1) <= 1u;
			flag2 = flag3;
		}
		return flag2;
	}
}
