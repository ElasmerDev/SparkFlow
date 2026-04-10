// -----------------------------------------------------------------------------
// File: AgentAuthTokenProtector.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Security/AgentAuthTokenProtector.cs
// Summary:
//   Implements the AgentAuthTokenProtector component.
//
// Responsibilities:
//   - Provide the implementation for AgentAuthTokenProtector
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Security.Cryptography;
using System.Text;

namespace SparkFlow.Server.Application.Agents.Security;

public static class AgentAuthTokenProtector
{
	public static (string RawToken, string TokenHash) Create()
	{
		byte[] bytes = RandomNumberGenerator.GetBytes(32);
		string text = Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_')
			.TrimEnd('=');
		return (RawToken: text, TokenHash: ComputeHash(text));
	}

	public static string ComputeHash(string rawToken)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(rawToken, "rawToken");
		byte[] bytes = Encoding.UTF8.GetBytes(rawToken);
		byte[] inArray = SHA256.HashData(bytes);
		return Convert.ToHexString(inArray);
	}
}
