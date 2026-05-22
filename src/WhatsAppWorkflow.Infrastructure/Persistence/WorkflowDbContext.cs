using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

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
