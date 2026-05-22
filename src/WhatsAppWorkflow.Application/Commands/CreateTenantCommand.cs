using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record CreateTenantCommand(string Name, string Slug) : IRequest<CreateTenantResult>;
