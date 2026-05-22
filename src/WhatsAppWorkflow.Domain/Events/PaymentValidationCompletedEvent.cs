using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed record PaymentValidationCompletedEvent(Guid PaymentValidationId, Guid PaymentId, PaymentValidationStatus Status, DateTimeOffset OccurredAt) : IDomainEvent;
