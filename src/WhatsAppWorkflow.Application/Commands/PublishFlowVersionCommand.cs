using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record PublishFlowVersionCommand(Guid FlowId, Guid VersionId) : IRequest<PublishFlowVersionResult>;
