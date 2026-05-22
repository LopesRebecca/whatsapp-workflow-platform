using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record AttachmentReceivedEvent(Guid AttachmentId, SubmissionId SubmissionId, AttachmentType AttachmentType, DateTimeOffset OccurredAt) : IDomainEvent;
