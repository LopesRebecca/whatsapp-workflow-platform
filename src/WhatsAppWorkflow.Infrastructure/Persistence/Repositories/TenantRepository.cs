using Microsoft.EntityFrameworkCore;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class TenantRepository(WorkflowDbContext dbContext) : ITenantRepository
{
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
        => dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();

    public Task<Tenant?> GetByIdAsync(TenantId tenantId, CancellationToken cancellationToken)
        => dbContext.Tenants.FirstOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
}
