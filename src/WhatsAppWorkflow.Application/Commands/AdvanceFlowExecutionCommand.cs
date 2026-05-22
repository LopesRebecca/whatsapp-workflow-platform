using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record AdvanceFlowExecutionCommand(Guid FlowExecutionId, string StepKey, string Answer) : IRequest<AdvanceFlowExecutionResult>;
