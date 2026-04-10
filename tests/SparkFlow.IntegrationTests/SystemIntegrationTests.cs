// -----------------------------------------------------------------------------
// File: SystemIntegrationTests.cs
// Path: ./tests/SparkFlow.IntegrationTests/SystemIntegrationTests.cs
// Summary:
//   Implements the SystemIntegrationTests component.
//
// Responsibilities:
//   - Provide the implementation for SystemIntegrationTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Infrastructure.Persistence;
using Xunit;

namespace SparkFlow.IntegrationTests;

public sealed class SystemIntegrationTests : IClassFixture<SparkFlowWebApplicationFactory>
{
    private readonly SparkFlowWebApplicationFactory _factory;

    public SystemIntegrationTests(SparkFlowWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AgentClient_Can_Register_And_Heartbeat_Against_Server()
    {
        using var httpClient = _factory.CreateClient();
        var serverApiClient = new ServerApiClient(httpClient);
        var registrationRequest = CreateRegistrationRequest();

        var registerResult = await serverApiClient.RegisterAsync(registrationRequest);

        Assert.True(registerResult.IsSuccess);
        Assert.NotNull(registerResult.Value);
        Assert.False(string.IsNullOrWhiteSpace(registerResult.Value!.WorkerAuthToken));

        var heartbeatResult = await serverApiClient.SendHeartbeatAsync(new HeartbeatRequest
        {
            WorkerAuthToken = registerResult.Value.WorkerAuthToken
        });

        Assert.True(heartbeatResult.IsSuccess);
        Assert.NotNull(heartbeatResult.Value);
        Assert.True(heartbeatResult.Value!.Accepted);
    }

    [Fact]
    public async Task JobsEndpoint_RequiresValidAgentBearerToken()
    {
        using var httpClient = _factory.CreateClient();

        var response = await httpClient.PostAsJsonAsync("/api/jobs/next", new GetNextJobRequest
        {
            AgentId = Guid.NewGuid(),
            RequestedAtUtc = DateTime.UtcNow,
            HostName = "host-without-auth"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task JobsEndpoint_RejectsMismatchedAgentId_WhenBearerTokenBelongsToAnotherAgent()
    {
        using var httpClient = _factory.CreateClient();
        var serverApiClient = new ServerApiClient(httpClient);
        var registerResult = await serverApiClient.RegisterAsync(CreateRegistrationRequest());

        Assert.True(registerResult.IsSuccess);
        Assert.NotNull(registerResult.Value);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/jobs/next")
        {
            Content = JsonContent.Create(new GetNextJobRequest
            {
                AgentId = Guid.NewGuid(),
                RequestedAtUtc = DateTime.UtcNow,
                HostName = "host-mismatch"
            })
        };

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            registerResult.Value!.WorkerAuthToken);

        var response = await httpClient.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Agent_CanReceiveBootstrapJob_AndReportResult()
    {
        using var httpClient = _factory.CreateClient();
        var serverApiClient = new ServerApiClient(httpClient);
        var registerResult = await serverApiClient.RegisterAsync(CreateRegistrationRequest());

        Assert.True(registerResult.IsSuccess);
        Assert.NotNull(registerResult.Value);

        var heartbeatResult = await serverApiClient.SendHeartbeatAsync(new HeartbeatRequest
        {
            WorkerAuthToken = registerResult.Value.WorkerAuthToken
        });

        Assert.True(heartbeatResult.IsSuccess);
        Assert.NotNull(heartbeatResult.Value);
        Assert.True(heartbeatResult.Value!.Accepted);

        var nextJobResult = await serverApiClient.GetNextJobAsync(
            new GetNextJobRequest
            {
                AgentId = registerResult.Value.AgentId,
                RequestedAtUtc = DateTime.UtcNow,
                HostName = "host-valid",
                AgentVersion = "1.0.0"
            },
            registerResult.Value.WorkerAuthToken);

        Assert.True(nextJobResult.IsSuccess);
        Assert.NotNull(nextJobResult.Value);
        Assert.True(nextJobResult.Value!.HasJob);
        Assert.NotNull(nextJobResult.Value.JobId);
        Assert.Equal("SparkFlow", nextJobResult.Value.ModuleName);
        Assert.Equal("self-test", nextJobResult.Value.TaskName);

        var reportResult = await serverApiClient.ReportJobResultAsync(
            new ReportJobResultRequest
            {
                JobId = nextJobResult.Value.JobId!.Value,
                AgentId = registerResult.Value.AgentId,
                Status = "Succeeded",
                StartedAtUtc = DateTime.UtcNow.AddSeconds(-1),
                CompletedAtUtc = DateTime.UtcNow,
                OutputJson = """{"result":"ok"}"""
            },
            registerResult.Value.WorkerAuthToken);

        Assert.True(reportResult.IsSuccess);
        Assert.NotNull(reportResult.Value);
        Assert.True(reportResult.Value!.Accepted);

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var storedJob = await dbContext.Jobs.SingleAsync(job => job.JobId == nextJobResult.Value.JobId.Value);

        Assert.Equal(JobStatus.Succeeded, storedJob.Status);
        Assert.Equal(registerResult.Value.AgentId, storedJob.AssignedAgentId);
        Assert.Equal("""{"result":"ok"}""", storedJob.OutputJson);
    }

    [Fact]
    public async Task ExpiredAssignedJob_IsRequeued_AndReacquiredOnNextPoll()
    {
        using var httpClient = _factory.CreateClient();
        var serverApiClient = new ServerApiClient(httpClient);
        var registerResult = await serverApiClient.RegisterAsync(CreateRegistrationRequest());

        Assert.True(registerResult.IsSuccess);
        Assert.NotNull(registerResult.Value);

        var firstJobResult = await serverApiClient.GetNextJobAsync(
            new GetNextJobRequest
            {
                AgentId = registerResult.Value!.AgentId,
                RequestedAtUtc = DateTime.UtcNow,
                HostName = "host-expired",
                AgentVersion = "1.0.0"
            },
            registerResult.Value.WorkerAuthToken);

        Assert.True(firstJobResult.IsSuccess);
        Assert.NotNull(firstJobResult.Value);
        Assert.True(firstJobResult.Value!.HasJob);
        Assert.NotNull(firstJobResult.Value.JobId);

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Jobs SET LeaseExpiresAtUtc = {DateTimeOffset.UtcNow.AddMinutes(-5)} WHERE JobId = {firstJobResult.Value.JobId.Value}");
        }

        var reacquiredJobResult = await serverApiClient.GetNextJobAsync(
            new GetNextJobRequest
            {
                AgentId = registerResult.Value.AgentId,
                RequestedAtUtc = DateTime.UtcNow,
                HostName = "host-expired",
                AgentVersion = "1.0.0"
            },
            registerResult.Value.WorkerAuthToken);

        Assert.True(reacquiredJobResult.IsSuccess);
        Assert.NotNull(reacquiredJobResult.Value);
        Assert.True(reacquiredJobResult.Value!.HasJob);
        Assert.Equal(firstJobResult.Value.JobId, reacquiredJobResult.Value.JobId);

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var storedJob = await dbContext.Jobs.SingleAsync(job => job.JobId == firstJobResult.Value.JobId.Value);

            Assert.Equal(JobStatus.Assigned, storedJob.Status);
            Assert.Equal(2, storedJob.AttemptCount);
            Assert.NotNull(storedJob.LeaseExpiresAtUtc);
            Assert.True(storedJob.LeaseExpiresAtUtc > DateTimeOffset.UtcNow);
        }
    }

    private static RegisterAgentRequest CreateRegistrationRequest()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];

        return new RegisterAgentRequest
        {
            InstallationId = $"agent-{suffix}",
            MachineFingerprint = $"machine-{suffix}",
            ProtocolVersion = "1.0.0",
            DisplayName = $"Agent {suffix}",
            HostName = $"host-{suffix}"
        };
    }
}
