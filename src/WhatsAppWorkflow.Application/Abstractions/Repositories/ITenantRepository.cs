using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    Task<Tenant?> GetByIdAsync(TenantId tenantId, CancellationToken cancellationToken);
}
