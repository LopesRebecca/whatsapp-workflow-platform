using MediatR;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;
using WhatsAppWorkflow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console();
});

builder.Services.AddHealthChecks();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddOpenTelemetry();

var app = builder.Build();

app.MapHealthChecks("/health", new HealthCheckOptions());

app.MapPost("/api/tenants", async (CreateTenantCommand command, ISender sender, CancellationToken cancellationToken) =>
{
    var result = await sender.Send(command, cancellationToken);
    return Results.Created($"/api/tenants/{result.Id}", result);
});

app.MapGet("/api/tenants/{id:guid}", async (Guid id, ITenantRepository tenantRepository, CancellationToken cancellationToken) =>
{
    var tenant = await tenantRepository.GetByIdAsync(new TenantId(id), cancellationToken);
    return tenant is null ? Results.NotFound() : Results.Ok(tenant);
});

app.MapPost("/api/flows", async (CreateFlowCommand command, ISender sender, CancellationToken cancellationToken) =>
{
    var result = await sender.Send(command, cancellationToken);
    return Results.Created($"/api/flows/{result.Id}", result);
});

app.MapGet("/api/flows/{id:guid}", async (Guid id, IFlowRepository flowRepository, CancellationToken cancellationToken) =>
{
    var flow = await flowRepository.GetByIdAsync(new FlowId(id), cancellationToken);
    return flow is null ? Results.NotFound() : Results.Ok(flow);
});

app.MapPost("/api/flows/{id:guid}/versions/{versionId:guid}/publish", async (Guid id, Guid versionId, ISender sender, CancellationToken cancellationToken) =>
{
    var result = await sender.Send(new PublishFlowVersionCommand(id, versionId), cancellationToken);
    return Results.Ok(result);
});

app.MapGet("/api/whatsapp/webhook", (HttpRequest request, IConfiguration configuration) =>
{
    var verifyToken = request.Query["hub.verify_token"].ToString();
    var challenge = request.Query["hub.challenge"].ToString();
    var expectedVerifyToken = configuration["WhatsApp:VerifyToken"];

    if (!string.IsNullOrWhiteSpace(expectedVerifyToken) && verifyToken == expectedVerifyToken)
    {
        return Results.Ok(challenge);
    }

    return Results.Unauthorized();
});

app.MapPost("/api/whatsapp/webhook", async (ReceiveWhatsAppWebhookCommand command, ISender sender, CancellationToken cancellationToken) =>
{
    var result = await sender.Send(command, cancellationToken);
    return Results.Accepted($"/api/conversations/{command.PhoneNumber}", result);
});

app.MapGet("/api/submissions", async (ICurrentTenantProvider currentTenantProvider, ISubmissionRepository submissionRepository, CancellationToken cancellationToken) =>
{
    var tenantId = currentTenantProvider.GetCurrentTenantId();
    var submissions = await submissionRepository.ListAsync(tenantId, cancellationToken);
    return Results.Ok(submissions);
});

app.MapGet("/api/submissions/{id:guid}", async (Guid id, ISubmissionRepository submissionRepository, CancellationToken cancellationToken) =>
{
    var submission = await submissionRepository.GetByIdAsync(new SubmissionId(id), cancellationToken);
    return submission is null ? Results.NotFound() : Results.Ok(submission);
});

app.MapGet("/api/conversations/{phoneNumber}", async (string phoneNumber, ICurrentTenantProvider currentTenantProvider, IConversationSessionRepository conversationRepository, CancellationToken cancellationToken) =>
{
    var tenantId = currentTenantProvider.GetCurrentTenantId();
    var conversation = await conversationRepository.GetByPhoneNumberAsync(tenantId, new PhoneNumber(phoneNumber), cancellationToken);
    return conversation is null ? Results.NotFound() : Results.Ok(conversation);
});

app.MapPost("/api/agent/intent/preview", async (AgentIntentPreviewRequest request, IAgentOrchestrator orchestrator, CancellationToken cancellationToken) =>
{
    var result = await orchestrator.PreviewIntentAsync(request.Message, cancellationToken);
    return Results.Ok(result);
});

// TODO: add JWT authentication, tenant authorization, and tenant resolution middleware.

app.Run();

public partial class Program;
