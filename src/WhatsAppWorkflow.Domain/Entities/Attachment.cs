using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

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
