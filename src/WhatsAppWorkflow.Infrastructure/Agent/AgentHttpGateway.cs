using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Agent.Contracts.Responses;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class AgentHttpGateway(HttpClient httpClient, IOptions<AgentOptions> options) : IAgentGateway
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly AgentOptions _options = options.Value;

    public Task<AgentProcessMessageResponse> ProcessMessageAsync(AgentProcessMessageRequest request, CancellationToken cancellationToken)
        => PostAsync<AgentProcessMessageRequest, AgentProcessMessageResponse>("v1/messages/process", request, cancellationToken);

    public Task<AgentIntentResult> ClassifyIntentAsync(AgentClassifyIntentRequest request, CancellationToken cancellationToken)
        => PostAsync<AgentClassifyIntentRequest, AgentIntentResult>("v1/intents/classify", request, cancellationToken);

    public Task<AgentExtractedFieldsResponse> ExtractFieldsAsync(AgentExtractFieldsRequest request, CancellationToken cancellationToken)
        => PostAsync<AgentExtractFieldsRequest, AgentExtractedFieldsResponse>("v1/fields/extract", request, cancellationToken);

    public Task<AgentAnalyzePaymentProofResponse> AnalyzePaymentProofAsync(AgentAnalyzePaymentProofRequest request, CancellationToken cancellationToken)
        => PostAsync<AgentAnalyzePaymentProofRequest, AgentAnalyzePaymentProofResponse>("v1/payments/analyze-proof", request, cancellationToken);

    private async Task<TResponse> PostAsync<TRequest, TResponse>(string relativePath, TRequest request, CancellationToken cancellationToken)
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, relativePath)
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };

        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            httpRequest.Headers.Add("X-Agent-Api-Key", _options.ApiKey);
        }

        using var response = await httpClient.SendAsync(httpRequest, cancellationToken);
        response.EnsureSuccessStatusCode();

        if (response.Content.Headers.ContentLength == 0)
        {
            throw new InvalidOperationException($"Agent endpoint '{relativePath}' returned an empty response body.");
        }

        var result = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);
        return result ?? throw new InvalidOperationException($"Agent endpoint '{relativePath}' returned an empty or invalid JSON payload.");
    }
}
