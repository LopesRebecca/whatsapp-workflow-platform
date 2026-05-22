using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record RequestHumanReviewCommand(Guid FlowExecutionId, string? Reason) : IRequest<RequestHumanReviewResult>;
