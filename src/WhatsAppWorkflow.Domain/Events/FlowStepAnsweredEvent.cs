using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record FlowStepAnsweredEvent(Guid FlowExecutionId, string StepKey, string Answer, DateTimeOffset OccurredAt) : IDomainEvent;
