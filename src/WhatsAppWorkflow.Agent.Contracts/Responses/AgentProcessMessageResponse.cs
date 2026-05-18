using System.Collections.ObjectModel;
using WhatsAppWorkflow.Agent.Contracts.Tools;

namespace WhatsAppWorkflow.Agent.Contracts.Responses;

public sealed record AgentProcessMessageResponse
{
    public AgentProcessMessageResponse(
        AgentIntentResult intent,
        string? replyMessage,
        AgentToolDecision toolDecision,
        IReadOnlyCollection<AgentToolCall>? toolCalls = null,
        IReadOnlyDictionary<string, string?>? metadata = null)
    {
        Intent = intent;
        ReplyMessage = replyMessage;
        ToolDecision = toolDecision;
        ToolCalls = toolCalls?.ToArray() ?? [];
        Metadata = metadata is null
            ? EmptyMetadata
            : new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(metadata));
    }

    private static readonly IReadOnlyDictionary<string, string?> EmptyMetadata =
        new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>());

    public AgentIntentResult Intent { get; init; }

    public string? ReplyMessage { get; init; }

    public AgentToolDecision ToolDecision { get; init; }

    public IReadOnlyCollection<AgentToolCall> ToolCalls { get; init; }

    public IReadOnlyDictionary<string, string?> Metadata { get; init; }
}
