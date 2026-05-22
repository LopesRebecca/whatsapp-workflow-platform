namespace WhatsAppWorkflow.SharedKernel;

public sealed record AgentInteractionCompletedEvent(
    Guid InteractionId,
    Guid TenantId,
    string IntentType,
    string DecisionType,
    string? ReplyMessage,
    DateTimeOffset OccurredAt) : IDomainEvent;
