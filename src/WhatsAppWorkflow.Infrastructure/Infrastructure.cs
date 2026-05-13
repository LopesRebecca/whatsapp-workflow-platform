using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Agent;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;
using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");

        services.AddDbContext<WorkflowDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseInMemoryDatabase("whatsapp-workflow-platform");
                return;
            }

            options.UseNpgsql(connectionString);
        });

        services.AddHttpContextAccessor();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IFlowRepository, FlowRepository>();
        services.AddScoped<ISubmissionRepository, SubmissionRepository>();
        services.AddScoped<IFlowExecutionRepository, FlowExecutionRepository>();
        services.AddScoped<IConversationSessionRepository, ConversationSessionRepository>();
        services.AddScoped<IAttachmentStorage, MinioAttachmentStorage>();
        services.AddScoped<IMessagePublisher, RabbitMqMessagePublisher>();
        services.AddScoped<IWhatsAppMessageSender, StubWhatsAppMessageSender>();
        services.AddScoped<IAgentOrchestrator, KeywordBasedAgentOrchestrator>();
        services.AddScoped<IPaymentProofAnalyzer, StubPaymentProofAnalyzer>();
        services.AddScoped<IPixValidationService, StubPixValidationService>();
        services.AddScoped<ICurrentTenantProvider, HttpContextCurrentTenantProvider>();

        return services;
    }
}

public sealed class WorkflowDbContext(DbContextOptions<WorkflowDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Flow> Flows => Set<Flow>();
    public DbSet<FlowVersion> FlowVersions => Set<FlowVersion>();
    public DbSet<FlowStep> FlowSteps => Set<FlowStep>();
    public DbSet<FlowExecution> FlowExecutions => Set<FlowExecution>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<SubmissionField> SubmissionFields => Set<SubmissionField>();
    public DbSet<ConversationSession> ConversationSessions => Set<ConversationSession>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentValidation> PaymentValidations => Set<PaymentValidation>();
    public DbSet<AgentInteraction> AgentInteractions => Set<AgentInteraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(ConfigureTenant);
        modelBuilder.Entity<Flow>(ConfigureFlow);
        modelBuilder.Entity<FlowVersion>(ConfigureFlowVersion);
        modelBuilder.Entity<FlowStep>(ConfigureFlowStep);
        modelBuilder.Entity<FlowExecution>(ConfigureFlowExecution);
        modelBuilder.Entity<Submission>(ConfigureSubmission);
        modelBuilder.Entity<SubmissionField>(ConfigureSubmissionField);
        modelBuilder.Entity<ConversationSession>(ConfigureConversationSession);
        modelBuilder.Entity<Attachment>(ConfigureAttachment);
        modelBuilder.Entity<Payment>(ConfigurePayment);
        modelBuilder.Entity<PaymentValidation>(ConfigurePaymentValidation);
        modelBuilder.Entity<AgentInteraction>(ConfigureAgentInteraction);
    }

    private static void ConfigureTenant(EntityTypeBuilder<Tenant> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new TenantId(x));
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureFlow(EntityTypeBuilder<Flow> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new FlowId(x));
        builder.Property(x => x.TenantId).HasConversion(x => x.Value, x => new TenantId(x));
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.HasMany(x => x.Versions).WithOne().HasForeignKey(x => x.FlowId).OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureFlowVersion(EntityTypeBuilder<FlowVersion> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FlowId).HasConversion(x => x.Value, x => new FlowId(x));
        builder.HasMany(x => x.Steps).WithOne().HasForeignKey(x => x.FlowVersionId).OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureFlowStep(EntityTypeBuilder<FlowStep> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Prompt).HasMaxLength(2000).IsRequired();
    }

    private static void ConfigureFlowExecution(EntityTypeBuilder<FlowExecution> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).HasConversion(x => x.Value, x => new TenantId(x));
        builder.Property(x => x.FlowId).HasConversion(x => x.Value, x => new FlowId(x));
        builder.Property(x => x.SubmissionId).HasConversion(x => x.Value, x => new SubmissionId(x));
        builder.Property(x => x.PhoneNumber)
            .HasConversion(x => x.Value, x => new PhoneNumber(x))
            .HasMaxLength(20)
            .IsRequired();
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureSubmission(EntityTypeBuilder<Submission> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new SubmissionId(x));
        builder.Property(x => x.TenantId).HasConversion(x => x.Value, x => new TenantId(x));
        builder.Property(x => x.FlowId).HasConversion(x => x.Value, x => new FlowId(x));
        builder.HasMany(x => x.Fields).WithOne().HasForeignKey(x => x.SubmissionId).OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureSubmissionField(EntityTypeBuilder<SubmissionField> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SubmissionId).HasConversion(x => x.Value, x => new SubmissionId(x));
        builder.Property(x => x.Key).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Value).HasMaxLength(4000);
    }

    private static void ConfigureConversationSession(EntityTypeBuilder<ConversationSession> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TenantId).HasConversion(x => x.Value, x => new TenantId(x));
        builder.Property(x => x.PhoneNumber)
            .HasConversion(x => x.Value, x => new PhoneNumber(x))
            .HasMaxLength(20)
            .IsRequired();
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureAttachment(EntityTypeBuilder<Attachment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SubmissionId).HasConversion(x => x.Value, x => new SubmissionId(x));
        builder.Property(x => x.FileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
        builder.Property(x => x.StorageKey).HasMaxLength(500).IsRequired();
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigurePayment(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SubmissionId).HasConversion(x => x.Value, x => new SubmissionId(x));
        builder.OwnsOne(x => x.Amount, money =>
        {
            money.Property(x => x.Amount).HasColumnName("Amount");
            money.Property(x => x.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
        builder.Property(x => x.PixTransactionId)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => string.IsNullOrWhiteSpace(x) ? null : new PixTransactionId(x))
            .HasMaxLength(120);
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigurePaymentValidation(EntityTypeBuilder<PaymentValidation> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Reason).HasMaxLength(500);
        builder.Ignore(x => x.DomainEvents);
    }

    private static void ConfigureAgentInteraction(EntityTypeBuilder<AgentInteraction> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Input).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.Output).HasMaxLength(4000);
        builder.Ignore(x => x.DomainEvents);
    }
}

internal sealed class TenantRepository(WorkflowDbContext dbContext) : ITenantRepository
{
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
        => dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();

    public Task<Tenant?> GetByIdAsync(TenantId tenantId, CancellationToken cancellationToken)
        => dbContext.Tenants.FirstOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
}

internal sealed class FlowRepository(WorkflowDbContext dbContext) : IFlowRepository
{
    public Task AddAsync(Flow flow, CancellationToken cancellationToken)
        => dbContext.Flows.AddAsync(flow, cancellationToken).AsTask();

    public Task<Flow?> GetByIdAsync(FlowId flowId, CancellationToken cancellationToken)
        => dbContext.Flows
            .Include(x => x.Versions)
            .ThenInclude(x => x.Steps)
            .FirstOrDefaultAsync(x => x.Id == flowId, cancellationToken);

    public Task<FlowVersion?> GetPublishedVersionAsync(FlowId flowId, CancellationToken cancellationToken)
        => dbContext.FlowVersions
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(x => x.FlowId == flowId && x.Status == FlowStatus.Published, cancellationToken);
}

internal sealed class SubmissionRepository(WorkflowDbContext dbContext) : ISubmissionRepository
{
    public Task AddAsync(Submission submission, CancellationToken cancellationToken)
        => dbContext.Submissions.AddAsync(submission, cancellationToken).AsTask();

    public Task<Submission?> GetByIdAsync(SubmissionId submissionId, CancellationToken cancellationToken)
        => dbContext.Submissions
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);

    public async Task<IReadOnlyCollection<Submission>> ListAsync(TenantId? tenantId, CancellationToken cancellationToken)
    {
        var query = dbContext.Submissions.Include(x => x.Fields).AsQueryable();
        if (tenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task AddAttachmentAsync(Attachment attachment, CancellationToken cancellationToken)
        => dbContext.Attachments.AddAsync(attachment, cancellationToken).AsTask();

    public Task<Attachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken)
        => dbContext.Attachments.FirstOrDefaultAsync(x => x.Id == attachmentId, cancellationToken);

    public Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken)
        => dbContext.Payments.AddAsync(payment, cancellationToken).AsTask();

    public Task AddPaymentValidationAsync(PaymentValidation paymentValidation, CancellationToken cancellationToken)
        => dbContext.PaymentValidations.AddAsync(paymentValidation, cancellationToken).AsTask();
}

internal sealed class FlowExecutionRepository(WorkflowDbContext dbContext) : IFlowExecutionRepository
{
    public Task AddAsync(FlowExecution flowExecution, CancellationToken cancellationToken)
        => dbContext.FlowExecutions.AddAsync(flowExecution, cancellationToken).AsTask();

    public Task<FlowExecution?> GetByIdAsync(Guid flowExecutionId, CancellationToken cancellationToken)
        => dbContext.FlowExecutions.FirstOrDefaultAsync(x => x.Id == flowExecutionId, cancellationToken);
}

internal sealed class ConversationSessionRepository(WorkflowDbContext dbContext) : IConversationSessionRepository
{
    public Task AddAsync(ConversationSession session, CancellationToken cancellationToken)
        => dbContext.ConversationSessions.AddAsync(session, cancellationToken).AsTask();

    public Task<ConversationSession?> GetByPhoneNumberAsync(TenantId? tenantId, PhoneNumber phoneNumber, CancellationToken cancellationToken)
    {
        var query = dbContext.ConversationSessions.AsQueryable();
        if (tenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        return query.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);
    }
}

internal sealed class EfUnitOfWork(WorkflowDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => dbContext.SaveChangesAsync(cancellationToken);
}

internal sealed class HttpContextCurrentTenantProvider(IHttpContextAccessor httpContextAccessor) : ICurrentTenantProvider
{
    public TenantId? GetCurrentTenantId()
    {
        var rawValue = httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        return Guid.TryParse(rawValue, out var tenantId) ? new TenantId(tenantId) : null;
    }
}

internal sealed class MinioAttachmentStorage(ILogger<MinioAttachmentStorage> logger) : IAttachmentStorage
{
    public async Task<StoredAttachment> SaveAsync(AttachmentUploadRequest request, CancellationToken cancellationToken)
    {
        await Task.Yield();
        var storageKey = $"{request.TenantScope}/{Guid.NewGuid():N}/{request.FileName}";
        logger.LogInformation("Attachment persisted with storage key {StorageKey}. Stub MinIO integration active.", storageKey);
        return new StoredAttachment(storageKey, new Uri($"https://minio.local/{storageKey}"));
    }
}

internal sealed class RabbitMqMessagePublisher(ILogger<RabbitMqMessagePublisher> logger) : IMessagePublisher
{
    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : IDomainEvent
    {
        logger.LogInformation("Publishing event {EventType} at {OccurredAt}. Stub RabbitMQ publisher active.", typeof(TEvent).Name, @event.OccurredAt);
        return Task.CompletedTask;
    }
}

internal sealed class StubWhatsAppMessageSender(ILogger<StubWhatsAppMessageSender> logger) : IWhatsAppMessageSender
{
    public Task SendTextAsync(PhoneNumber phoneNumber, string message, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending WhatsApp message to {PhoneNumber}. Stub sender active. Message: {Message}", phoneNumber.Value, message);
        return Task.CompletedTask;
    }
}

internal sealed class StubPaymentProofAnalyzer(ILogger<StubPaymentProofAnalyzer> logger) : IPaymentProofAnalyzer
{
    public Task<PaymentProofAnalysisResult> AnalyzeAsync(Attachment attachment, CancellationToken cancellationToken)
    {
        logger.LogInformation("Analyzing attachment {AttachmentId}. Stub payment proof analyzer active.", attachment.Id);
        var isPixProof = attachment.AttachmentType == AttachmentType.PixProof;
        return Task.FromResult(new PaymentProofAnalysisResult(
            isPixProof ? 150m : null,
            "BRL",
            isPixProof ? $"pix-{attachment.Id:N}" : null,
            isPixProof ? 0.89m : 0.12m));
    }
}

internal sealed class StubPixValidationService(ILogger<StubPixValidationService> logger) : IPixValidationService
{
    public Task<PixValidationResult> ValidateAsync(PaymentProofAnalysisResult analysis, CancellationToken cancellationToken)
    {
        var isValid = analysis.Amount.HasValue && !string.IsNullOrWhiteSpace(analysis.PixTransactionId) && analysis.ConfidenceScore >= 0.8m;
        logger.LogInformation("PIX validation executed. Stub service active. Result: {IsValid}", isValid);
        return Task.FromResult(new PixValidationResult(
            isValid,
            isValid ? "PIX proof matched deterministic validation rules." : "Payment proof requires manual review.",
            analysis.PixTransactionId));
    }
}
