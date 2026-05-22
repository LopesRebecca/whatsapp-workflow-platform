using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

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
