// -----------------------------------------------------------------------------
// File: AgentBearerAuthenticationHandler.cs
// Path: ./src/Server/SparkFlow.Server.Api/Infrastructure/Authentication/AgentBearerAuthenticationHandler.cs
// Summary:
//   Implements the AgentBearerAuthenticationHandler component.
//
// Responsibilities:
//   - Provide the implementation for AgentBearerAuthenticationHandler
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SparkFlow.Server.Application.Agents.Security;
using SparkFlow.Server.Domain.Interfaces;

namespace SparkFlow.Server.Api.Infrastructure.Authentication;

public sealed class AgentBearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IAgentRepository _agentRepository;

    public AgentBearerAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IAgentRepository agentRepository)
        : base(options, logger, encoder)
    {
        _agentRepository = agentRepository;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authorizationValues))
        {
            return AuthenticateResult.NoResult();
        }

        if (!AuthenticationHeaderValue.TryParse(authorizationValues.ToString(), out var headerValue) ||
            !string.Equals(headerValue.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(headerValue.Parameter))
        {
            return AuthenticateResult.Fail("A valid Bearer token is required.");
        }

        var tokenHash = AgentAuthTokenProtector.ComputeHash(headerValue.Parameter);
        var agent = await _agentRepository.GetByAuthTokenHashAsync(tokenHash, Context.RequestAborted);

        if (agent is null)
        {
            return AuthenticateResult.Fail("The supplied Agent bearer token is invalid.");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, agent.AgentId.ToString()),
            new Claim(AgentAuthenticationDefaults.AgentIdClaimType, agent.AgentId.ToString()),
            new Claim(AgentAuthenticationDefaults.InstallationIdClaimType, agent.InstallationId),
            new Claim(AgentAuthenticationDefaults.AdminStateClaimType, agent.AdminState.ToString()),
            new Claim(AgentAuthenticationDefaults.TrustStateClaimType, agent.TrustState.ToString())
        };

        var identity = new ClaimsIdentity(claims, AgentAuthenticationDefaults.SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, AgentAuthenticationDefaults.SchemeName);

        return AuthenticateResult.Success(ticket);
    }
}
