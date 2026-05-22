using Microsoft.EntityFrameworkCore;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class FlowExecutionRepository(WorkflowDbContext dbContext) : IFlowExecutionRepository
{
    public Task AddAsync(FlowExecution flowExecution, CancellationToken cancellationToken)
        => dbContext.FlowExecutions.AddAsync(flowExecution, cancellationToken).AsTask();

    public Task<FlowExecution?> GetByIdAsync(Guid flowExecutionId, CancellationToken cancellationToken)
        => dbContext.FlowExecutions.FirstOrDefaultAsync(x => x.Id == flowExecutionId, cancellationToken);
}
