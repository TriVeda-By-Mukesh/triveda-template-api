using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrivedaTemplate.Application.Abstractions;

namespace TrivedaTemplate.Infrastructure.Jobs;

public sealed class ChannelJobQueue : IBackgroundJobQueue
{
    private readonly Channel<string> _channel = Channel.CreateBounded<string>(
        new BoundedChannelOptions(256)
        {
            FullMode = BoundedChannelFullMode.Wait
        });

    public ValueTask EnqueueAsync(string payload, CancellationToken ct = default)
        => _channel.Writer.WriteAsync(payload, ct);

    public ValueTask<string> DequeueAsync(CancellationToken ct)
        => _channel.Reader.ReadAsync(ct);
}

public sealed class BackgroundJobWorker(
    IBackgroundJobQueue queue,
    ILogger<BackgroundJobWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Background job worker started.");
        while (!stoppingToken.IsCancellationRequested)
        {
            var payload = await queue.DequeueAsync(stoppingToken);
            // Replace with webhook dispatch, email delivery, or report generation.
            logger.LogInformation("Processed background job: {Payload}", payload);
        }
    }
}
