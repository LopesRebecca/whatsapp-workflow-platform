using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        services.AddAgentIntegration(configuration);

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
        services.AddScoped<IPaymentProofAnalyzer, StubPaymentProofAnalyzer>();
        services.AddScoped<IPixValidationService, StubPixValidationService>();
        services.AddScoped<ICurrentTenantProvider, HttpContextCurrentTenantProvider>();

        return services;
    }
}
