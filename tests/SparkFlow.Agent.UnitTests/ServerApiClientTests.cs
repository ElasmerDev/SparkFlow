// -----------------------------------------------------------------------------
// File: ServerApiClientTests.cs
// Path: ./tests/SparkFlow.Agent.UnitTests/ServerApiClientTests.cs
// Summary:
//   Implements the ServerApiClientTests component.
//
// Responsibilities:
//   - Provide the implementation for ServerApiClientTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Agents.Responses;
using Xunit;

namespace SparkFlow.Agent.UnitTests;

public sealed class ServerApiClientTests
{
    [Fact]
    public async Task RegisterAsync_ReturnsSuccess_WhenServerReturnsRawDto()
    {
        var payload = JsonSerializer.Serialize(
            new RegisterAgentResponse
            {
                AgentId = Guid.NewGuid(),
                WorkerAuthToken = "runtime-token",
                RegisteredAtUtc = DateTimeOffset.UtcNow,
                AdminState = "Active",
                TrustState = "Trusted"
            },
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            }))
        {
            BaseAddress = new Uri("http://localhost/")
        };

        var serverApiClient = new ServerApiClient(httpClient);

        var result = await serverApiClient.RegisterAsync(new RegisterAgentRequest
        {
            InstallationId = "agent-1",
            MachineFingerprint = "machine-1",
            ProtocolVersion = "1.0.0",
            DisplayName = "Agent One",
            HostName = "host-1"
        });

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("runtime-token", result.Value!.WorkerAuthToken);
        Assert.Equal("Active", result.Value.AdminState);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsFailure_WhenServerReturnsProblemDetails()
    {
        const string problemDetails =
            """
            {
              "type": "https://httpstatuses.com/409",
              "title": "Request processing failed.",
              "status": 409,
              "detail": "InstallationId conflict detected.",
              "errorCode": "installation_conflict"
            }
            """;

        using var httpClient = new HttpClient(new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent(problemDetails, Encoding.UTF8, "application/problem+json")
            }))
        {
            BaseAddress = new Uri("http://localhost/")
        };

        var serverApiClient = new ServerApiClient(httpClient);

        var result = await serverApiClient.RegisterAsync(new RegisterAgentRequest
        {
            InstallationId = "agent-1",
            MachineFingerprint = "machine-2",
            ProtocolVersion = "1.0.0",
            DisplayName = "Agent Two",
            HostName = "host-2"
        });

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("installation_conflict", result.Error!.Code);
        Assert.Equal("InstallationId conflict detected.", result.Error.Message);
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseFactory;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_responseFactory(request));
        }
    }
}
