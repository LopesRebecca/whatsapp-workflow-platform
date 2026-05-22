using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record AnalyzePaymentProofResult(Guid AttachmentId, PaymentValidationStatus Status, decimal? Amount, string? PixTransactionId, string Reason);
