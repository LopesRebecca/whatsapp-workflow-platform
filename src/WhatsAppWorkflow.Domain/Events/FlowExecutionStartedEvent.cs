using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record FlowExecutionStartedEvent(Guid FlowExecutionId, FlowId FlowId, TenantId TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
