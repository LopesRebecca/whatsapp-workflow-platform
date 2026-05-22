using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record PublishFlowVersionResult(Guid FlowId, Guid VersionId, FlowStatus Status);
