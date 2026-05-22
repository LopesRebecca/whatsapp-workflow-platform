using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class CreateTenantCommandHandler(ITenantRepository tenantRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTenantCommand, CreateTenantResult>
{
    public async Task<CreateTenantResult> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = new Tenant(TenantId.New(), request.Name, request.Slug);
        await tenantRepository.AddAsync(tenant, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTenantResult(tenant.Id.Value, tenant.Name, tenant.Slug);
    }
}
