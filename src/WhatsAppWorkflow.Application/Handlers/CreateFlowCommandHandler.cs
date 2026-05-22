using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class CreateFlowCommandHandler(IFlowRepository flowRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFlowCommand, CreateFlowResult>
{
    public async Task<CreateFlowResult> Handle(CreateFlowCommand request, CancellationToken cancellationToken)
    {
        var flow = new Flow(FlowId.New(), new TenantId(request.TenantId), request.Name, request.Description);
        var steps = request.Steps
            .OrderBy(x => x.Order)
            .Select(x => new FlowStep(Guid.NewGuid(), x.Order, x.Key, x.Prompt, x.Type, x.IsRequired))
            .ToList();

        var version = flow.AddVersion(steps);

        await flowRepository.AddAsync(flow, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateFlowResult(flow.Id.Value, version.Id, flow.Name, flow.Status);
    }
}
