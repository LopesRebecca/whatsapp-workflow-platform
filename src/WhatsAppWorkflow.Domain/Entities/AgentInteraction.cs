using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class AgentInteraction : AggregateRoot<Guid>
{
    private AgentInteraction()
        : base(Guid.Empty)
    {
    }

    public AgentInteraction(Guid id, Guid flowExecutionId, AgentIntentType intentType, string input, string? output)
        : base(id)
    {
        FlowExecutionId = flowExecutionId;
        IntentType = intentType;
        Input = input.Trim();
        Output = output?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;

        Raise(new AgentInteractionRequestedEvent(flowExecutionId, Guid.Empty, input, CreatedAt));
    }

    public Guid FlowExecutionId { get; private set; }
    public AgentIntentType IntentType { get; private set; }
    public string Input { get; private set; } = string.Empty;
    public string? Output { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
