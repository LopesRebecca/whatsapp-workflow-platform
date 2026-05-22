namespace WhatsAppWorkflow.Application;

public sealed record ReceiveWhatsAppWebhookResult(Guid SessionId, bool Accepted, string Message);
