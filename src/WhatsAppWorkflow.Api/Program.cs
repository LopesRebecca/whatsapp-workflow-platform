using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console();
});

builder.Services.AddHealthChecks();
builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddOpenTelemetry();

var app = builder.Build();

app.MapHealthChecks("/health", new HealthCheckOptions());
app.MapControllers();

// TODO: add JWT authentication, tenant authorization, and tenant resolution middleware.

app.Run();
