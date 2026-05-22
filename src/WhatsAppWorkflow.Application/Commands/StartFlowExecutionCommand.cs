using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record StartFlowExecutionCommand(Guid FlowId, string PhoneNumber) : IRequest<StartFlowExecutionResult>;
