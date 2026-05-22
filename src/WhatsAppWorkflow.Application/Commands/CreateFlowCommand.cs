using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record CreateFlowCommand(Guid TenantId, string Name, string Description, IReadOnlyCollection<FlowStepDefinitionModel> Steps) : IRequest<CreateFlowResult>;
