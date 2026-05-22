using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record CreateFlowResult(Guid Id, Guid InitialVersionId, string Name, FlowStatus Status);
