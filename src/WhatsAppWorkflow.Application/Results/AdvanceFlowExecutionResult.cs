using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record AdvanceFlowExecutionResult(Guid FlowExecutionId, FlowExecutionStatus Status, int CurrentStepOrder);
