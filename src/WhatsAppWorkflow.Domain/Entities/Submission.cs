using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class Submission : AggregateRoot<SubmissionId>
{
    private Submission()
        : base(default)
    {
    }

    public Submission(SubmissionId id, TenantId tenantId, FlowId flowId)
        : base(id)
    {
        TenantId = tenantId;
        FlowId = flowId;
        Status = SubmissionStatus.InProgress;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public TenantId TenantId { get; private set; }
    public FlowId FlowId { get; private set; }
    public SubmissionStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public List<SubmissionField> Fields { get; private set; } = [];

    public void SetField(string key, string? value)
    {
        var field = Fields.SingleOrDefault(x => x.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (field is null)
        {
            Fields.Add(new SubmissionField(Guid.NewGuid(), Id, key, value));
            return;
        }

        field.UpdateValue(value);
    }

    public void Complete(Guid flowExecutionId)
    {
        Status = SubmissionStatus.Completed;
        Raise(new SubmissionCompletedEvent(Id, flowExecutionId, DateTimeOffset.UtcNow));
    }
}
