namespace WhatsAppWorkflow.Workers;

public sealed class AttachmentAnalysisWorker(ILogger<AttachmentAnalysisWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Attachment analysis worker heartbeat at {Timestamp}.", DateTimeOffset.UtcNow);
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
