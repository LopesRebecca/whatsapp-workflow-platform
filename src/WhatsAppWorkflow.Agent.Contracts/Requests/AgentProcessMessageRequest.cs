using System.Collections.ObjectModel;

namespace WhatsAppWorkflow.Agent.Contracts.Requests;

public sealed record AgentProcessMessageRequest
{
    public AgentProcessMessageRequest(
        Guid tenantId,
        Guid conversationSessionId,
        Guid? flowExecutionId,
        string phoneNumber,
        string message,
        IReadOnlyCollection<string>? allowedTools = null,
        IReadOnlyDictionary<string, string?>? context = null)
    {
        TenantId = tenantId;
        ConversationSessionId = conversationSessionId;
        FlowExecutionId = flowExecutionId;
        PhoneNumber = phoneNumber;
        Message = message;
        AllowedTools = allowedTools?.ToArray() ?? [];
        Context = context is null
            ? EmptyContext
            : new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(context));
    }

    private static readonly IReadOnlyDictionary<string, string?> EmptyContext =
        new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>());

    public Guid TenantId { get; init; }

    public Guid ConversationSessionId { get; init; }

    public Guid? FlowExecutionId { get; init; }

    public string PhoneNumber { get; init; }

    public string Message { get; init; }

    public IReadOnlyCollection<string> AllowedTools { get; init; }

    public IReadOnlyDictionary<string, string?> Context { get; init; }
}
