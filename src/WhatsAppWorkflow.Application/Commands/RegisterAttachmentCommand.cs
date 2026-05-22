using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record RegisterAttachmentCommand(Guid SubmissionId, AttachmentType AttachmentType, string FileName, string ContentType, byte[] Content) : IRequest<RegisterAttachmentResult>;
