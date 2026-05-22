using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class FlowVersion : Entity<Guid>
{
    private FlowVersion()
        : base(Guid.Empty)
    {
    }

    public FlowVersion(Guid id, FlowId flowId, int versionNumber, IReadOnlyCollection<FlowStep> steps)
        : base(id)
    {
        FlowId = flowId;
        VersionNumber = versionNumber;
        Status = FlowStatus.Draft;
        Steps = steps.OrderBy(x => x.Order).ToList();
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public FlowId FlowId { get; private set; }
    public int VersionNumber { get; private set; }
    public FlowStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public List<FlowStep> Steps { get; private set; } = [];

    public void Publish()
    {
        if (Steps.Count == 0)
        {
            throw new InvalidOperationException("A flow version must contain at least one step before publishing.");
        }

        Status = FlowStatus.Published;
        PublishedAt = DateTimeOffset.UtcNow;
    }
}
