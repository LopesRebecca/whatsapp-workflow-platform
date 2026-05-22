using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface IWhatsAppMessageSender
{
    Task SendTextAsync(PhoneNumber phoneNumber, string message, CancellationToken cancellationToken);
}
