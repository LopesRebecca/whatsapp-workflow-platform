using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class Tenant : AggregateRoot<TenantId>
{
    private Tenant()
        : base(default)
    {
    }

    public Tenant(TenantId id, string name, string slug)
        : base(id)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Tenant name is required.", nameof(name)) : name.Trim();
        Slug = string.IsNullOrWhiteSpace(slug) ? throw new ArgumentException("Tenant slug is required.", nameof(slug)) : slug.Trim().ToLowerInvariant();
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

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

public sealed class FlowStep : Entity<Guid>
{
    private FlowStep()
        : base(Guid.Empty)
    {
    }

    public FlowStep(Guid id, int order, string key, string prompt, FlowStepType type, bool isRequired)
        : base(id)
    {
        Order = order;
        Key = string.IsNullOrWhiteSpace(key) ? throw new ArgumentException("Step key is required.", nameof(key)) : key.Trim();
        Prompt = string.IsNullOrWhiteSpace(prompt) ? throw new ArgumentException("Step prompt is required.", nameof(prompt)) : prompt.Trim();
        Type = type;
        IsRequired = isRequired;
    }

    public Guid FlowVersionId { get; private set; }
    public int Order { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string Prompt { get; private set; } = string.Empty;
    public FlowStepType Type { get; private set; }
    public bool IsRequired { get; private set; }
}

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

public sealed class SubmissionField : Entity<Guid>
{
    private SubmissionField()
        : base(Guid.Empty)
    {
    }

    public SubmissionField(Guid id, SubmissionId submissionId, string key, string? value)
        : base(id)
    {
        SubmissionId = submissionId;
        Key = string.IsNullOrWhiteSpace(key) ? throw new ArgumentException("Field key is required.", nameof(key)) : key.Trim();
        Value = value?.Trim();
    }

    public SubmissionId SubmissionId { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string? Value { get; private set; }

    public void UpdateValue(string? value)
    {
        Value = value?.Trim();
    }
}

public sealed class ConversationSession : AggregateRoot<Guid>
{
    private ConversationSession()
        : base(Guid.Empty)
    {
    }

    public ConversationSession(Guid id, TenantId tenantId, PhoneNumber phoneNumber)
        : base(id)
    {
        TenantId = tenantId;
        PhoneNumber = phoneNumber;
        Status = ConversationStatus.Active;
        StartedAt = DateTimeOffset.UtcNow;
        UpdatedAt = StartedAt;
    }

    public TenantId TenantId { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; } = new("5511000000000");
    public ConversationStatus Status { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void MarkWaitingForHuman()
    {
        Status = ConversationStatus.WaitingForHuman;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public sealed class Attachment : AggregateRoot<Guid>
{
    private Attachment()
        : base(Guid.Empty)
    {
    }

    public Attachment(Guid id, SubmissionId submissionId, AttachmentType attachmentType, string fileName, string contentType, string storageKey)
        : base(id)
    {
        SubmissionId = submissionId;
        AttachmentType = attachmentType;
        FileName = fileName.Trim();
        ContentType = contentType.Trim();
        StorageKey = storageKey.Trim();
        CreatedAt = DateTimeOffset.UtcNow;

        Raise(new AttachmentReceivedEvent(id, submissionId, attachmentType, CreatedAt));
        if (attachmentType == AttachmentType.PixProof)
        {
            Raise(new PaymentProofReceivedEvent(id, submissionId, CreatedAt));
        }
    }

    public SubmissionId SubmissionId { get; private set; }
    public AttachmentType AttachmentType { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class Payment : AggregateRoot<Guid>
{
    private Payment()
        : base(Guid.Empty)
    {
    }

    public Payment(Guid id, SubmissionId submissionId, Money amount, PaymentStatus status, PixTransactionId? pixTransactionId)
        : base(id)
    {
        SubmissionId = submissionId;
        Amount = amount;
        Status = status;
        PixTransactionId = pixTransactionId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public SubmissionId SubmissionId { get; private set; }
    public Money Amount { get; private set; } = new(0m);
    public PaymentStatus Status { get; private set; }
    public PixTransactionId? PixTransactionId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class PaymentValidation : AggregateRoot<Guid>
{
    private PaymentValidation()
        : base(Guid.Empty)
    {
    }

    public PaymentValidation(Guid id, Guid paymentId, PaymentValidationStatus status, string? reason)
        : base(id)
    {
        PaymentId = paymentId;
        Status = status;
        Reason = reason;
        ValidatedAt = DateTimeOffset.UtcNow;

        Raise(new PaymentValidationCompletedEvent(id, paymentId, status, ValidatedAt));
    }

    public Guid PaymentId { get; private set; }
    public PaymentValidationStatus Status { get; private set; }
    public string? Reason { get; private set; }
    public DateTimeOffset ValidatedAt { get; private set; }
}

public sealed class AgentInteraction : AggregateRoot<Guid>
{
    private AgentInteraction()
        : base(Guid.Empty)
    {
    }

    public AgentInteraction(Guid id, Guid flowExecutionId, AgentIntentType intentType, string input, string? output)
        : base(id)
    {
        FlowExecutionId = flowExecutionId;
        IntentType = intentType;
        Input = input.Trim();
        Output = output?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;

        Raise(new AgentInteractionRequestedEvent(flowExecutionId, intentType, input, CreatedAt));
    }

    public Guid FlowExecutionId { get; private set; }
    public AgentIntentType IntentType { get; private set; }
    public string Input { get; private set; } = string.Empty;
    public string? Output { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
