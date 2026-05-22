using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class PublishFlowVersionCommandHandler(IFlowRepository flowRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<PublishFlowVersionCommand, PublishFlowVersionResult>
{
    public async Task<PublishFlowVersionResult> Handle(PublishFlowVersionCommand request, CancellationToken cancellationToken)
    {
        var flow = await flowRepository.GetByIdAsync(new FlowId(request.FlowId), cancellationToken)
            ?? throw new InvalidOperationException($"Flow {request.FlowId} was not found.");

        var version = flow.PublishVersion(request.VersionId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PublishFlowVersionResult(flow.Id.Value, version.Id, flow.Status);
    }
}
