// -----------------------------------------------------------------------------
// File: ClaimsPrincipalExtensions.cs
// Path: ./src/Server/SparkFlow.Server.Api/Extensions/ClaimsPrincipalExtensions.cs
// Summary:
//   Implements the ClaimsPrincipalExtensions component.
//
// Responsibilities:
//   - Provide the implementation for ClaimsPrincipalExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Security.Claims;
using SparkFlow.Server.Api.Infrastructure.Authentication;

namespace SparkFlow.Server.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredAgentId(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var rawAgentId = user.FindFirstValue(AgentAuthenticationDefaults.AgentIdClaimType);

        if (!Guid.TryParse(rawAgentId, out var agentId))
        {
            throw new UnauthorizedAccessException("The authenticated Agent identifier is missing.");
        }

        return agentId;
    }
}
