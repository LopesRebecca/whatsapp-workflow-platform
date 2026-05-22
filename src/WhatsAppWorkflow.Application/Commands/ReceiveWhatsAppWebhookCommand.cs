using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record ReceiveWhatsAppWebhookCommand(string PhoneNumber, string? MessageText, string? ExternalMessageId) : IRequest<ReceiveWhatsAppWebhookResult>;
