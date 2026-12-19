namespace TrivedaTemplate.Application.Abstractions;

public interface IBackgroundJobQueue
{
    ValueTask EnqueueAsync(string payload, CancellationToken ct = default);
    ValueTask<string> DequeueAsync(CancellationToken ct);
}
