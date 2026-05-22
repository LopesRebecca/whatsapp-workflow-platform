using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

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
