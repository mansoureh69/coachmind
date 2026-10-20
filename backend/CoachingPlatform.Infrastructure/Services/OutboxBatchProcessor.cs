using System.Text.Json;
using CoachingPlatform.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CoachingPlatform.Infrastructure.Services;

internal sealed class OutboxBatchProcessor(
    CoachingPlatform.Infrastructure.Persistence.CoachingPlatformDbContext context,
    IPublisher publisher,
    ILogger<OutboxBatchProcessor> logger)
{
    private const int BatchSize = 20;
    private const int MaxAttempts = 5;

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var messages = await context.OutboxMessages
            .Where(m =>
                m.ProcessedOnUtc == null
                && m.AttemptCount < MaxAttempts
                && (m.NextAttemptOnUtc == null || m.NextAttemptOnUtc <= now))
            .OrderBy(m => m.OccurredOnUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var eventType = Type.GetType(message.Type);
                if (eventType is null)
                {
                    logger.LogError("Outbox: unknown event type {Type}", message.Type);
                    message.Error = $"Unknown type: {message.Type}";
                    message.AttemptCount++;
                    continue;
                }

                var domainEvent = (IDomainEvent?)JsonSerializer.Deserialize(message.Payload, eventType);
                if (domainEvent is null)
                {
                    message.Error = "Failed to deserialize payload.";
                    message.AttemptCount++;
                    continue;
                }

                await publisher.Publish(domainEvent, cancellationToken);

                message.ProcessedOnUtc = DateTime.UtcNow;
                message.Error = null;
            }
            catch (Exception ex)
            {
                message.AttemptCount++;
                message.Error = ex.Message;
                // Exponential backoff: 30s, 2m, 8m, 30m, ...
                message.NextAttemptOnUtc = DateTime.UtcNow.AddSeconds(30 * Math.Pow(4, message.AttemptCount - 1));

                logger.LogError(ex,
                    "Outbox: failed to process message {Id} (attempt {Attempt})", message.Id, message.AttemptCount);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
