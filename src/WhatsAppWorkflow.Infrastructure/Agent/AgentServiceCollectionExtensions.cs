using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

internal static class AgentServiceCollectionExtensions
{
    public static IServiceCollection AddAgentIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AgentOptions>(configuration.GetSection("Agent"));
        services.Configure<InternalAgentOptions>(configuration.GetSection("InternalAgent"));
        services.AddHttpClient<IAgentGateway, AgentHttpGateway>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AgentOptions>>().Value;
            if (string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                throw new InvalidOperationException("Agent:BaseUrl must be configured.");
            }

            client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds <= 0 ? 30 : options.TimeoutSeconds);
        });

        return services;
    }
}
