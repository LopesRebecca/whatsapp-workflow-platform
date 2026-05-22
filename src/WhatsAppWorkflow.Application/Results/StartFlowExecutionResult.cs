using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record StartFlowExecutionResult(Guid FlowExecutionId, Guid SubmissionId, FlowExecutionStatus Status, int CurrentStepOrder);
