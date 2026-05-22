using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Agent.Contracts.Responses;

namespace WhatsAppWorkflow.Application;

public interface IAgentGateway
{
    Task<AgentProcessMessageResponse> ProcessMessageAsync(AgentProcessMessageRequest request, CancellationToken cancellationToken);
    Task<AgentIntentResult> ClassifyIntentAsync(AgentClassifyIntentRequest request, CancellationToken cancellationToken);
    Task<AgentExtractedFieldsResponse> ExtractFieldsAsync(AgentExtractFieldsRequest request, CancellationToken cancellationToken);
    Task<AgentAnalyzePaymentProofResponse> AnalyzePaymentProofAsync(AgentAnalyzePaymentProofRequest request, CancellationToken cancellationToken);
}
