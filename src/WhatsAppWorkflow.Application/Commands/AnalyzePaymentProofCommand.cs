using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record AnalyzePaymentProofCommand(Guid AttachmentId) : IRequest<AnalyzePaymentProofResult>;
