using System.Collections.ObjectModel;
using WhatsAppWorkflow.Agent.Contracts.Enums;

namespace WhatsAppWorkflow.Agent.Contracts.Responses;

public sealed record AgentExtractedFieldsResponse
{
    public AgentExtractedFieldsResponse(IReadOnlyDictionary<string, string?> fields, AgentConfidenceLevel confidenceLevel, string? reason)
    {
        Fields = new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(fields));
        ConfidenceLevel = confidenceLevel;
        Reason = reason;
    }

    public IReadOnlyDictionary<string, string?> Fields { get; init; }

    public AgentConfidenceLevel ConfidenceLevel { get; init; }

    public string? Reason { get; init; }
}
