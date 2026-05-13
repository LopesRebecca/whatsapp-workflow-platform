using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record FlowExecutionStartedEvent(Guid FlowExecutionId, FlowId FlowId, TenantId TenantId, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record FlowStepAnsweredEvent(Guid FlowExecutionId, string StepKey, string Answer, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record SubmissionCompletedEvent(SubmissionId SubmissionId, Guid FlowExecutionId, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record AttachmentReceivedEvent(Guid AttachmentId, SubmissionId SubmissionId, AttachmentType AttachmentType, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record PaymentProofReceivedEvent(Guid AttachmentId, SubmissionId SubmissionId, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record PaymentValidationCompletedEvent(Guid PaymentValidationId, Guid PaymentId, PaymentValidationStatus Status, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record AgentInteractionRequestedEvent(Guid FlowExecutionId, AgentIntentType IntentType, string Input, DateTimeOffset OccurredAt) : IDomainEvent;
