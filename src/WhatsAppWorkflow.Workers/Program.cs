using Serilog;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Infrastructure;
using WhatsAppWorkflow.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddHostedService<AttachmentAnalysisWorker>();
builder.Services.AddHostedService<PaymentProcessingWorker>();
builder.Services.AddHostedService<NotificationWorker>();

builder.Services.AddSerilog(configuration =>
{
    configuration.WriteTo.Console();
});

var host = builder.Build();
await host.RunAsync();
