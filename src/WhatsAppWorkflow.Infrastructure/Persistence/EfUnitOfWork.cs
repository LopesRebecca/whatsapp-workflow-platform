using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class EfUnitOfWork(WorkflowDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}
