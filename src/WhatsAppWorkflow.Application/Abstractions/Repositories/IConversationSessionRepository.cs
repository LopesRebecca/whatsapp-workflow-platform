using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface IConversationSessionRepository
{
    Task AddAsync(ConversationSession session, CancellationToken cancellationToken);
    Task<ConversationSession?> GetByPhoneNumberAsync(TenantId? tenantId, PhoneNumber phoneNumber, CancellationToken cancellationToken);
}
