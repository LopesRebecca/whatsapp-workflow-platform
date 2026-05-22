using Microsoft.EntityFrameworkCore;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class ConversationSessionRepository(WorkflowDbContext dbContext) : IConversationSessionRepository
{
    public Task AddAsync(ConversationSession session, CancellationToken cancellationToken)
        => dbContext.ConversationSessions.AddAsync(session, cancellationToken).AsTask();

    public Task<ConversationSession?> GetByPhoneNumberAsync(TenantId? tenantId, PhoneNumber phoneNumber, CancellationToken cancellationToken)
    {
        var query = dbContext.ConversationSessions.AsQueryable();
        if (tenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        return query.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);
    }
}
