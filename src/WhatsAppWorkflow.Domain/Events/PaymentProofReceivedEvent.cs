using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record PaymentProofReceivedEvent(Guid AttachmentId, SubmissionId SubmissionId, DateTimeOffset OccurredAt) : IDomainEvent;
