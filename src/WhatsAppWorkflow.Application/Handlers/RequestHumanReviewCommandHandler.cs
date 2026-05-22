using MediatR;

namespace WhatsAppWorkflow.Application;

internal sealed class RequestHumanReviewCommandHandler
    : IRequestHandler<RequestHumanReviewCommand, RequestHumanReviewResult>
{
    public Task<RequestHumanReviewResult> Handle(RequestHumanReviewCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new RequestHumanReviewResult(
            request.FlowExecutionId,
            "queued",
            string.IsNullOrWhiteSpace(request.Reason) ? "Manual review requested by agent tool." : request.Reason));
    }
}
