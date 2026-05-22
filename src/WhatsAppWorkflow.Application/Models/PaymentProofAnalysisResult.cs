namespace WhatsAppWorkflow.Application;

public sealed record PaymentProofAnalysisResult(decimal? Amount, string Currency, string? PixTransactionId, decimal ConfidenceScore);
