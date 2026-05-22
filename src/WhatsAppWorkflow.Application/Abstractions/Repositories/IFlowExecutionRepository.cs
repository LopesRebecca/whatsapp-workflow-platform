using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface IFlowExecutionRepository
{
    Task AddAsync(FlowExecution flowExecution, CancellationToken cancellationToken);
    Task<FlowExecution?> GetByIdAsync(Guid flowExecutionId, CancellationToken cancellationToken);
}
