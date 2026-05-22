namespace WhatsAppWorkflow.Application;

public sealed record PixValidationResult(bool IsValid, string Reason, string? ExternalReference);
