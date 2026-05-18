using MediatR;
using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Agent.Contracts.Tools;
using WhatsAppWorkflow.Domain;
using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Application;

internal sealed class CreateTenantCommandHandler(ITenantRepository tenantRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTenantCommand, CreateTenantResult>
{
    public async Task<CreateTenantResult> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = new Tenant(TenantId.New(), request.Name, request.Slug);
        await tenantRepository.AddAsync(tenant, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTenantResult(tenant.Id.Value, tenant.Name, tenant.Slug);
    }
}

internal sealed class CreateFlowCommandHandler(IFlowRepository flowRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFlowCommand, CreateFlowResult>
{
    public async Task<CreateFlowResult> Handle(CreateFlowCommand request, CancellationToken cancellationToken)
    {
        var flow = new Flow(FlowId.New(), new TenantId(request.TenantId), request.Name, request.Description);
        var steps = request.Steps
            .OrderBy(x => x.Order)
            .Select(x => new FlowStep(Guid.NewGuid(), x.Order, x.Key, x.Prompt, x.Type, x.IsRequired))
            .ToList();

        var version = flow.AddVersion(steps);

        await flowRepository.AddAsync(flow, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateFlowResult(flow.Id.Value, version.Id, flow.Name, flow.Status);
    }
}

internal sealed class PublishFlowVersionCommandHandler(IFlowRepository flowRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<PublishFlowVersionCommand, PublishFlowVersionResult>
{
    public async Task<PublishFlowVersionResult> Handle(PublishFlowVersionCommand request, CancellationToken cancellationToken)
    {
        var flow = await flowRepository.GetByIdAsync(new FlowId(request.FlowId), cancellationToken)
            ?? throw new InvalidOperationException($"Flow {request.FlowId} was not found.");

        var version = flow.PublishVersion(request.VersionId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PublishFlowVersionResult(flow.Id.Value, version.Id, flow.Status);
    }
}

internal sealed class StartFlowExecutionCommandHandler(
    IFlowRepository flowRepository,
    ISubmissionRepository submissionRepository,
    IFlowExecutionRepository flowExecutionRepository,
    IConversationSessionRepository conversationSessionRepository,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork,
    ICurrentTenantProvider currentTenantProvider)
    : IRequestHandler<StartFlowExecutionCommand, StartFlowExecutionResult>
{
    public async Task<StartFlowExecutionResult> Handle(StartFlowExecutionCommand request, CancellationToken cancellationToken)
    {
        var flowId = new FlowId(request.FlowId);
        var flow = await flowRepository.GetByIdAsync(flowId, cancellationToken)
            ?? throw new InvalidOperationException($"Flow {request.FlowId} was not found.");

        var version = flow.Versions.FirstOrDefault(x => x.Status == FlowStatus.Published)
            ?? throw new InvalidOperationException("The flow does not have a published version.");

        var tenantId = currentTenantProvider.GetCurrentTenantId() ?? flow.TenantId;
        var phoneNumber = new PhoneNumber(request.PhoneNumber);
        var submission = new Submission(SubmissionId.New(), tenantId, flowId);
        var execution = new FlowExecution(Guid.NewGuid(), tenantId, flowId, version.Id, submission.Id, phoneNumber);
        var session = new ConversationSession(Guid.NewGuid(), tenantId, phoneNumber);

        await submissionRepository.AddAsync(submission, cancellationToken);
        await flowExecutionRepository.AddAsync(execution, cancellationToken);
        await conversationSessionRepository.AddAsync(session, cancellationToken);

        foreach (var domainEvent in execution.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        execution.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new StartFlowExecutionResult(execution.Id, submission.Id.Value, execution.Status, execution.CurrentStepOrder);
    }
}

internal sealed class AdvanceFlowExecutionCommandHandler(
    IFlowRepository flowRepository,
    ISubmissionRepository submissionRepository,
    IFlowExecutionRepository flowExecutionRepository,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AdvanceFlowExecutionCommand, AdvanceFlowExecutionResult>
{
    public async Task<AdvanceFlowExecutionResult> Handle(AdvanceFlowExecutionCommand request, CancellationToken cancellationToken)
    {
        var execution = await flowExecutionRepository.GetByIdAsync(request.FlowExecutionId, cancellationToken)
            ?? throw new InvalidOperationException($"Flow execution {request.FlowExecutionId} was not found.");

        var flow = await flowRepository.GetByIdAsync(execution.FlowId, cancellationToken)
            ?? throw new InvalidOperationException($"Flow {execution.FlowId.Value} was not found.");

        var version = flow.Versions.Single(x => x.Id == execution.FlowVersionId);
        var currentStep = version.Steps.Single(x => x.Order == execution.CurrentStepOrder);
        var submission = await submissionRepository.GetByIdAsync(execution.SubmissionId, cancellationToken)
            ?? throw new InvalidOperationException($"Submission {execution.SubmissionId.Value} was not found.");

        submission.SetField(currentStep.Key, request.Answer);
        execution.Advance(request.StepKey, request.Answer, version.Steps.Count);

        foreach (var domainEvent in execution.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        if (execution.Status == FlowExecutionStatus.Completed)
        {
            submission.Complete(execution.Id);
            foreach (var domainEvent in submission.DomainEvents)
            {
                await messagePublisher.PublishAsync(domainEvent, cancellationToken);
            }
            submission.ClearDomainEvents();
        }

        execution.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AdvanceFlowExecutionResult(execution.Id, execution.Status, execution.CurrentStepOrder);
    }
}

internal sealed class ReceiveWhatsAppWebhookCommandHandler(
    IConversationSessionRepository conversationSessionRepository,
    ICurrentTenantProvider currentTenantProvider,
    IAgentGateway agentGateway,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReceiveWhatsAppWebhookCommand, ReceiveWhatsAppWebhookResult>
{
    public async Task<ReceiveWhatsAppWebhookResult> Handle(ReceiveWhatsAppWebhookCommand request, CancellationToken cancellationToken)
    {
        var tenantId = currentTenantProvider.GetCurrentTenantId() ?? TenantId.New();
        var phoneNumber = new PhoneNumber(request.PhoneNumber);
        var session = await conversationSessionRepository.GetByPhoneNumberAsync(tenantId, phoneNumber, cancellationToken);

        if (session is null)
        {
            session = new ConversationSession(Guid.NewGuid(), tenantId, phoneNumber);
            await conversationSessionRepository.AddAsync(session, cancellationToken);
        }
        else
        {
            session.Touch();
        }

        if (!string.IsNullOrWhiteSpace(request.MessageText))
        {
            await messagePublisher.PublishAsync(
                new AgentInteractionRequestedEvent(
                    session.Id,
                    tenantId.Value,
                    request.MessageText,
                    DateTimeOffset.UtcNow),
                cancellationToken);

            var response = await agentGateway.ProcessMessageAsync(
                new AgentProcessMessageRequest(
                    tenantId.Value,
                    session.Id,
                    flowExecutionId: null,
                    phoneNumber.Value,
                    request.MessageText,
                    AllowedTools,
                    new Dictionary<string, string?>
                    {
                        ["source"] = "whatsapp-webhook"
                    }),
                cancellationToken);

            await messagePublisher.PublishAsync(
                new AgentInteractionCompletedEvent(
                    session.Id,
                    tenantId.Value,
                    response.Intent.IntentType.ToString(),
                    response.ToolDecision.DecisionType.ToString(),
                    response.ReplyMessage,
                    DateTimeOffset.UtcNow),
                cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new ReceiveWhatsAppWebhookResult(session.Id, true, "Webhook accepted.");
    }

    private static readonly string[] AllowedTools =
    [
        AgentToolName.StartFlow.ToString(),
        AgentToolName.AdvanceFlow.ToString(),
        AgentToolName.UpdateField.ToString(),
        AgentToolName.GetSubmissionStatus.ToString(),
        AgentToolName.RequestHumanReview.ToString()
    ];
}

internal sealed class RegisterAttachmentCommandHandler(
    ISubmissionRepository submissionRepository,
    IAttachmentStorage attachmentStorage,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterAttachmentCommand, RegisterAttachmentResult>
{
    public async Task<RegisterAttachmentResult> Handle(RegisterAttachmentCommand request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        await using var contentStream = new MemoryStream(request.Content, writable: false);
        var storedAttachment = await attachmentStorage.SaveAsync(
            new AttachmentUploadRequest(request.FileName, request.ContentType, contentStream, submission.TenantId.Value.ToString()),
            cancellationToken);

        var attachment = new Attachment(Guid.NewGuid(), submission.Id, request.AttachmentType, request.FileName, request.ContentType, storedAttachment.StorageKey);
        await submissionRepository.AddAttachmentAsync(attachment, cancellationToken);

        foreach (var domainEvent in attachment.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        attachment.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new RegisterAttachmentResult(attachment.Id, attachment.StorageKey);
    }
}

internal sealed class AnalyzePaymentProofCommandHandler(
    ISubmissionRepository submissionRepository,
    IPaymentProofAnalyzer paymentProofAnalyzer,
    IPixValidationService pixValidationService,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AnalyzePaymentProofCommand, AnalyzePaymentProofResult>
{
    public async Task<AnalyzePaymentProofResult> Handle(AnalyzePaymentProofCommand request, CancellationToken cancellationToken)
    {
        var attachment = await submissionRepository.GetAttachmentByIdAsync(request.AttachmentId, cancellationToken)
            ?? throw new InvalidOperationException($"Attachment {request.AttachmentId} was not found.");

        var analysis = await paymentProofAnalyzer.AnalyzeAsync(attachment, cancellationToken);
        var pixValidation = await pixValidationService.ValidateAsync(analysis, cancellationToken);

        var payment = new Payment(
            Guid.NewGuid(),
            attachment.SubmissionId,
            new Money(analysis.Amount ?? 0m, analysis.Currency),
            pixValidation.IsValid ? PaymentStatus.Approved : PaymentStatus.UnderReview,
            string.IsNullOrWhiteSpace(analysis.PixTransactionId) ? null : new PixTransactionId(analysis.PixTransactionId));

        var validationStatus = pixValidation.IsValid ? PaymentValidationStatus.Valid : PaymentValidationStatus.ManualReview;
        var paymentValidation = new PaymentValidation(Guid.NewGuid(), payment.Id, validationStatus, pixValidation.Reason);

        await submissionRepository.AddPaymentAsync(payment, cancellationToken);
        await submissionRepository.AddPaymentValidationAsync(paymentValidation, cancellationToken);

        foreach (var domainEvent in paymentValidation.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        paymentValidation.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AnalyzePaymentProofResult(attachment.Id, validationStatus, analysis.Amount, analysis.PixTransactionId, pixValidation.Reason);
    }
}

internal sealed class UpdateSubmissionFieldCommandHandler(
    ISubmissionRepository submissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSubmissionFieldCommand, UpdateSubmissionFieldResult>
{
    public async Task<UpdateSubmissionFieldResult> Handle(UpdateSubmissionFieldCommand request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        submission.SetField(request.Key, request.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateSubmissionFieldResult(request.SubmissionId, request.Key, request.Value);
    }
}

internal sealed class GetSubmissionStatusQueryHandler(ISubmissionRepository submissionRepository)
    : IRequestHandler<GetSubmissionStatusQuery, GetSubmissionStatusResult>
{
    public async Task<GetSubmissionStatusResult> Handle(GetSubmissionStatusQuery request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        var fields = submission.Fields.ToDictionary(x => x.Key, x => x.Value);
        return new GetSubmissionStatusResult(submission.Id.Value, submission.Status, fields);
    }
}

internal sealed class RequestHumanReviewCommandHandler
    : IRequestHandler<RequestHumanReviewCommand, RequestHumanReviewResult>
{
    public Task<RequestHumanReviewResult> Handle(RequestHumanReviewCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new RequestHumanReviewResult(
            request.FlowExecutionId,
            "queued",
            string.IsNullOrWhiteSpace(request.Reason) ? "Manual review requested by agent tool." : request.Reason));
    }
}
