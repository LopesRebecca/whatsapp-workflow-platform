using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record SubmissionCompletedEvent(SubmissionId SubmissionId, Guid FlowExecutionId, DateTimeOffset OccurredAt) : IDomainEvent;
