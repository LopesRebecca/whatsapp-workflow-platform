using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class Flow : AggregateRoot<FlowId>
{
    private Flow()
        : base(default)
    {
    }

    public Flow(FlowId id, TenantId tenantId, string name, string description)
        : base(id)
    {
        TenantId = tenantId;
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Flow name is required.", nameof(name)) : name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Status = FlowStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public TenantId TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public FlowStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public List<FlowVersion> Versions { get; private set; } = [];

    public FlowVersion AddVersion(IEnumerable<FlowStep> steps)
    {
        var nextVersion = Versions.Count + 1;
        var version = new FlowVersion(Guid.NewGuid(), Id, nextVersion, steps.ToList());
        Versions.Add(version);
        return version;
    }

    public FlowVersion PublishVersion(Guid versionId)
    {
        var version = Versions.SingleOrDefault(x => x.Id == versionId)
            ?? throw new InvalidOperationException($"Flow version {versionId} was not found.");

        version.Publish();
        Status = FlowStatus.Published;
        return version;
    }
}
