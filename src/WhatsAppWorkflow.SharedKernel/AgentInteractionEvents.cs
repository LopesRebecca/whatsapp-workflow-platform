namespace WhatsAppWorkflow.SharedKernel;

public sealed record AgentInteractionRequestedEvent(
    Guid InteractionId,
    Guid TenantId,
    string Input,
    DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record AgentInteractionCompletedEvent(
    Guid InteractionId,
    Guid TenantId,
    string IntentType,
    string DecisionType,
    string? ReplyMessage,
    DateTimeOffset OccurredAt) : IDomainEvent;
