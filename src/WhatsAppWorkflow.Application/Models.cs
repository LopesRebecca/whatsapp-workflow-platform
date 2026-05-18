using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record FlowStepDefinitionModel(int Order, string Key, string Prompt, FlowStepType Type, bool IsRequired);

public sealed record CreateTenantCommand(string Name, string Slug) : IRequest<CreateTenantResult>;
public sealed record CreateTenantResult(Guid Id, string Name, string Slug);

public sealed record CreateFlowCommand(Guid TenantId, string Name, string Description, IReadOnlyCollection<FlowStepDefinitionModel> Steps) : IRequest<CreateFlowResult>;
public sealed record CreateFlowResult(Guid Id, Guid InitialVersionId, string Name, FlowStatus Status);

public sealed record PublishFlowVersionCommand(Guid FlowId, Guid VersionId) : IRequest<PublishFlowVersionResult>;
public sealed record PublishFlowVersionResult(Guid FlowId, Guid VersionId, FlowStatus Status);

public sealed record StartFlowExecutionCommand(Guid FlowId, string PhoneNumber) : IRequest<StartFlowExecutionResult>;
public sealed record StartFlowExecutionResult(Guid FlowExecutionId, Guid SubmissionId, FlowExecutionStatus Status, int CurrentStepOrder);

public sealed record AdvanceFlowExecutionCommand(Guid FlowExecutionId, string StepKey, string Answer) : IRequest<AdvanceFlowExecutionResult>;
public sealed record AdvanceFlowExecutionResult(Guid FlowExecutionId, FlowExecutionStatus Status, int CurrentStepOrder);

public sealed record ReceiveWhatsAppWebhookCommand(string PhoneNumber, string? MessageText, string? ExternalMessageId) : IRequest<ReceiveWhatsAppWebhookResult>;
public sealed record ReceiveWhatsAppWebhookResult(Guid SessionId, bool Accepted, string Message);

public sealed record RegisterAttachmentCommand(Guid SubmissionId, AttachmentType AttachmentType, string FileName, string ContentType, byte[] Content) : IRequest<RegisterAttachmentResult>;
public sealed record RegisterAttachmentResult(Guid AttachmentId, string StorageKey);

public sealed record AnalyzePaymentProofCommand(Guid AttachmentId) : IRequest<AnalyzePaymentProofResult>;
public sealed record AnalyzePaymentProofResult(Guid AttachmentId, PaymentValidationStatus Status, decimal? Amount, string? PixTransactionId, string Reason);

public sealed record UpdateSubmissionFieldCommand(Guid SubmissionId, string Key, string Value) : IRequest<UpdateSubmissionFieldResult>;
public sealed record UpdateSubmissionFieldResult(Guid SubmissionId, string Key, string Value);

public sealed record GetSubmissionStatusQuery(Guid SubmissionId) : IRequest<GetSubmissionStatusResult>;
public sealed record GetSubmissionStatusResult(Guid SubmissionId, SubmissionStatus Status, IReadOnlyDictionary<string, string?> Fields);

public sealed record RequestHumanReviewCommand(Guid FlowExecutionId, string? Reason) : IRequest<RequestHumanReviewResult>;
public sealed record RequestHumanReviewResult(Guid FlowExecutionId, string ReviewStatus, string? Reason);

public sealed record StoredAttachment(string StorageKey, Uri Location);

public sealed record AttachmentUploadRequest(string FileName, string ContentType, Stream Content, string TenantScope);

public sealed record PaymentProofAnalysisResult(decimal? Amount, string Currency, string? PixTransactionId, decimal ConfidenceScore);

public sealed record PixValidationResult(bool IsValid, string Reason, string? ExternalReference);
