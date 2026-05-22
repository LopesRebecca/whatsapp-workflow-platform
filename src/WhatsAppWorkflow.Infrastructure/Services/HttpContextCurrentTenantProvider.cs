using Microsoft.AspNetCore.Http;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class HttpContextCurrentTenantProvider(IHttpContextAccessor httpContextAccessor) : ICurrentTenantProvider
{
    public TenantId? GetCurrentTenantId()
    {
        var rawValue = httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        return Guid.TryParse(rawValue, out var tenantId) ? new TenantId(tenantId) : null;
    }
}
