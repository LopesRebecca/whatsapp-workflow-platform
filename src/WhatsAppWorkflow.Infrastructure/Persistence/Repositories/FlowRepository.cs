using Microsoft.EntityFrameworkCore;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class FlowRepository(WorkflowDbContext dbContext) : IFlowRepository
{
    public Task AddAsync(Flow flow, CancellationToken cancellationToken)
        => dbContext.Flows.AddAsync(flow, cancellationToken).AsTask();

    public Task<Flow?> GetByIdAsync(FlowId flowId, CancellationToken cancellationToken)
        => dbContext.Flows
            .Include(x => x.Versions)
            .ThenInclude(x => x.Steps)
            .FirstOrDefaultAsync(x => x.Id == flowId, cancellationToken);

    public Task<FlowVersion?> GetPublishedVersionAsync(FlowId flowId, CancellationToken cancellationToken)
        => dbContext.FlowVersions
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(x => x.FlowId == flowId && x.Status == FlowStatus.Published, cancellationToken);
}
