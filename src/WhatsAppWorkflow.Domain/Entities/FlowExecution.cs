using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class FlowExecution : AggregateRoot<Guid>
{
    private FlowExecution()
        : base(Guid.Empty)
    {
    }

    public FlowExecution(Guid id, TenantId tenantId, FlowId flowId, Guid flowVersionId, SubmissionId submissionId, PhoneNumber phoneNumber)
        : base(id)
    {
        TenantId = tenantId;
        FlowId = flowId;
        FlowVersionId = flowVersionId;
        SubmissionId = submissionId;
        PhoneNumber = phoneNumber;
        CurrentStepOrder = 1;
        Status = FlowExecutionStatus.InProgress;
        StartedAt = DateTimeOffset.UtcNow;

        Raise(new FlowExecutionStartedEvent(id, flowId, tenantId, StartedAt));
    }

    public TenantId TenantId { get; private set; }
    public FlowId FlowId { get; private set; }
    public Guid FlowVersionId { get; private set; }
    public SubmissionId SubmissionId { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; } = new("5511000000000");
    public int CurrentStepOrder { get; private set; }
    public FlowExecutionStatus Status { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public void Advance(string stepKey, string answer, int totalSteps)
    {
        if (Status != FlowExecutionStatus.InProgress)
        {
            throw new InvalidOperationException("Only executions in progress can advance.");
        }

        Raise(new FlowStepAnsweredEvent(Id, stepKey, answer, DateTimeOffset.UtcNow));

        if (CurrentStepOrder >= totalSteps)
        {
            Status = FlowExecutionStatus.Completed;
            CompletedAt = DateTimeOffset.UtcNow;
            return;
        }

        CurrentStepOrder += 1;
    }
}
