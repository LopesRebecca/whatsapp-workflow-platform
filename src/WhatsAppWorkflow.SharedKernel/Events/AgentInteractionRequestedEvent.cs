namespace WhatsAppWorkflow.SharedKernel;

public sealed record AgentInteractionRequestedEvent(
    Guid InteractionId,
    Guid TenantId,
    string Input,
    DateTimeOffset OccurredAt) : IDomainEvent;
