// -----------------------------------------------------------------------------
// File: ServerApiClient.cs
// Path: ./src/Agent/SparkFlow.Agent.ServerClient/ServerApiClient.cs
// Summary:
//   Implements the ServerApiClient component.
//
// Responsibilities:
//   - Provide the implementation for ServerApiClient
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Agent.ServerClient;

public sealed class ServerApiClient
{
	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

	private readonly HttpClient _httpClient;

	public ServerApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<ServiceResult<RegisterAgentResponse>> RegisterAsync(RegisterAgentRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		try
		{
			using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/agents/register", request, cancellationToken);
			return await ReadResponseAsync<RegisterAgentResponse>(response, cancellationToken);
		}
		catch (HttpRequestException ex)
		{
			HttpRequestException exception = ex;
			return ServiceResult<RegisterAgentResponse>.Failure("transport_error", "Could not reach the SparkFlow server. " + exception.Message);
		}
		catch (JsonException ex2)
		{
			JsonException exception2 = ex2;
			return ServiceResult<RegisterAgentResponse>.Failure("invalid_response", "The server returned an unreadable registration response. " + exception2.Message);
		}
	}

	public async Task<ServiceResult<HeartbeatResponse>> SendHeartbeatAsync(HeartbeatRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		try
		{
			using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/agents/heartbeat", request, cancellationToken);
			return await ReadResponseAsync<HeartbeatResponse>(response, cancellationToken);
		}
		catch (HttpRequestException ex)
		{
			HttpRequestException exception = ex;
			return ServiceResult<HeartbeatResponse>.Failure("transport_error", "Could not reach the SparkFlow server. " + exception.Message);
		}
		catch (JsonException ex2)
		{
			JsonException exception2 = ex2;
			return ServiceResult<HeartbeatResponse>.Failure("invalid_response", "The server returned an unreadable heartbeat response. " + exception2.Message);
		}
	}

	public async Task<ServiceResult<GetNextJobResponse>> GetNextJobAsync(GetNextJobRequest request, string workerAuthToken, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		ArgumentException.ThrowIfNullOrWhiteSpace(workerAuthToken, "workerAuthToken");
		try
		{
			using HttpRequestMessage httpRequest = CreateAuthorizedJsonRequest(HttpMethod.Post, "api/jobs/next", request, workerAuthToken);
			using HttpResponseMessage response = await _httpClient.SendAsync(httpRequest, cancellationToken);
			return await ReadResponseAsync<GetNextJobResponse>(response, cancellationToken);
		}
		catch (HttpRequestException ex)
		{
			HttpRequestException exception = ex;
			return ServiceResult<GetNextJobResponse>.Failure("transport_error", "Could not reach the SparkFlow server. " + exception.Message);
		}
		catch (JsonException ex2)
		{
			JsonException exception2 = ex2;
			return ServiceResult<GetNextJobResponse>.Failure("invalid_response", "The server returned an unreadable job polling response. " + exception2.Message);
		}
	}

	public async Task<ServiceResult<ReportJobResultResponse>> ReportJobResultAsync(ReportJobResultRequest request, string workerAuthToken, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		ArgumentException.ThrowIfNullOrWhiteSpace(workerAuthToken, "workerAuthToken");
		try
		{
			using HttpRequestMessage httpRequest = CreateAuthorizedJsonRequest(HttpMethod.Post, "api/jobs/result", request, workerAuthToken);
			using HttpResponseMessage response = await _httpClient.SendAsync(httpRequest, cancellationToken);
			return await ReadResponseAsync<ReportJobResultResponse>(response, cancellationToken);
		}
		catch (HttpRequestException ex)
		{
			HttpRequestException exception = ex;
			return ServiceResult<ReportJobResultResponse>.Failure("transport_error", "Could not reach the SparkFlow server. " + exception.Message);
		}
		catch (JsonException ex2)
		{
			JsonException exception2 = ex2;
			return ServiceResult<ReportJobResultResponse>.Failure("invalid_response", "The server returned an unreadable job result response. " + exception2.Message);
		}
	}

	private static async Task<ServiceResult<TResponse>> ReadResponseAsync<TResponse>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		if (response.IsSuccessStatusCode)
		{
			TResponse payload = await response.Content.ReadFromJsonAsync<TResponse>(SerializerOptions, cancellationToken);
			if (payload == null)
			{
				return ServiceResult<TResponse>.Failure("invalid_response", "The server returned an empty success response.");
			}
			return ServiceResult<TResponse>.Success(payload);
		}
		return ServiceResult<TResponse>.Failure(CreateServiceError(response, await response.Content.ReadAsStringAsync(cancellationToken)));
	}

	private static ServiceError CreateServiceError(HttpResponseMessage response, string body)
	{
		string text = $"http_{response.StatusCode}";
		string text2 = (string.IsNullOrWhiteSpace(body) ? $"The server returned {response.StatusCode} ({response.StatusCode})." : body);
		if (string.IsNullOrWhiteSpace(body))
		{
			return new ServiceError(text, text2);
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(body);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return new ServiceError(text, text2);
			}
			JsonElement value;
			string text3 = ((rootElement.TryGetProperty("errorCode", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
			JsonElement value2;
			string text4 = ((rootElement.TryGetProperty("detail", out value2) && value2.ValueKind == JsonValueKind.String) ? value2.GetString() : null);
			JsonElement value3;
			string text5 = ((rootElement.TryGetProperty("title", out value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : null);
			return new ServiceError(string.IsNullOrWhiteSpace(text3) ? text : text3, string.IsNullOrWhiteSpace(text4) ? (text5 ?? text2) : text4);
		}
		catch (JsonException)
		{
			return new ServiceError(text, text2);
		}
	}

	private static HttpRequestMessage CreateAuthorizedJsonRequest<TRequest>(HttpMethod method, string uri, TRequest payload, string workerAuthToken)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, uri)
		{
			Content = JsonContent.Create(payload, null, SerializerOptions)
		};
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", workerAuthToken);
		return httpRequestMessage;
	}
}
