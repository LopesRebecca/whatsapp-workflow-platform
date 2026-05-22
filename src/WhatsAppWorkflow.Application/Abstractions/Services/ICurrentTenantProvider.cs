using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface ICurrentTenantProvider
{
    TenantId? GetCurrentTenantId();
}
