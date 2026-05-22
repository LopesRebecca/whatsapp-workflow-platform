using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class StubWhatsAppMessageSender(ILogger<StubWhatsAppMessageSender> logger) : IWhatsAppMessageSender
{
    public Task SendTextAsync(PhoneNumber phoneNumber, string message, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending WhatsApp message to {PhoneNumber}. Stub sender active. Message: {Message}", phoneNumber.Value, message);
        return Task.CompletedTask;
    }
}
