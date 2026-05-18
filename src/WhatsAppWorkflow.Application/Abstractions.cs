using Microsoft.Extensions.DependencyInjection;
using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Agent.Contracts.Responses;
using WhatsAppWorkflow.Domain;
using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Application;

public interface IFlowRepository
{
    Task AddAsync(Flow flow, CancellationToken cancellationToken);
    Task<Flow?> GetByIdAsync(FlowId flowId, CancellationToken cancellationToken);
    Task<FlowVersion?> GetPublishedVersionAsync(FlowId flowId, CancellationToken cancellationToken);
}

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    Task<Tenant?> GetByIdAsync(TenantId tenantId, CancellationToken cancellationToken);
}

public interface ISubmissionRepository
{
    Task AddAsync(Submission submission, CancellationToken cancellationToken);
    Task<Submission?> GetByIdAsync(SubmissionId submissionId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Submission>> ListAsync(TenantId? tenantId, CancellationToken cancellationToken);
    Task AddAttachmentAsync(Attachment attachment, CancellationToken cancellationToken);
    Task<Attachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken);
    Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken);
    Task AddPaymentValidationAsync(PaymentValidation paymentValidation, CancellationToken cancellationToken);
}

public interface IFlowExecutionRepository
{
    Task AddAsync(FlowExecution flowExecution, CancellationToken cancellationToken);
    Task<FlowExecution?> GetByIdAsync(Guid flowExecutionId, CancellationToken cancellationToken);
}

public interface IConversationSessionRepository
{
    Task AddAsync(ConversationSession session, CancellationToken cancellationToken);
    Task<ConversationSession?> GetByPhoneNumberAsync(TenantId? tenantId, PhoneNumber phoneNumber, CancellationToken cancellationToken);
}

public interface IAttachmentStorage
{
    Task<StoredAttachment> SaveAsync(AttachmentUploadRequest request, CancellationToken cancellationToken);
}

public interface IMessagePublisher
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : IDomainEvent;
}

public interface IWhatsAppMessageSender
{
    Task SendTextAsync(PhoneNumber phoneNumber, string message, CancellationToken cancellationToken);
}

public interface IAgentGateway
{
    Task<AgentProcessMessageResponse> ProcessMessageAsync(AgentProcessMessageRequest request, CancellationToken cancellationToken);
    Task<AgentIntentResult> ClassifyIntentAsync(AgentClassifyIntentRequest request, CancellationToken cancellationToken);
    Task<AgentExtractedFieldsResponse> ExtractFieldsAsync(AgentExtractFieldsRequest request, CancellationToken cancellationToken);
    Task<AgentAnalyzePaymentProofResponse> AnalyzePaymentProofAsync(AgentAnalyzePaymentProofRequest request, CancellationToken cancellationToken);
}

public interface IPaymentProofAnalyzer
{
    Task<PaymentProofAnalysisResult> AnalyzeAsync(Attachment attachment, CancellationToken cancellationToken);
}

public interface IPixValidationService
{
    Task<PixValidationResult> ValidateAsync(PaymentProofAnalysisResult analysis, CancellationToken cancellationToken);
}

public interface ICurrentTenantProvider
{
    TenantId? GetCurrentTenantId();
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        return services;
    }
}
