using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface IFlowRepository
{
    Task AddAsync(Flow flow, CancellationToken cancellationToken);
    Task<Flow?> GetByIdAsync(FlowId flowId, CancellationToken cancellationToken);
    Task<FlowVersion?> GetPublishedVersionAsync(FlowId flowId, CancellationToken cancellationToken);
}
