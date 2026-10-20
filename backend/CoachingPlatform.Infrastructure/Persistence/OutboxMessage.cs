namespace CoachingPlatform.Infrastructure.Persistence;

public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>When the domain event occurred (UTC).</summary>
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;

    /// <summary>Fully qualified CLR type name of the domain event.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>JSON-serialised domain event payload.</summary>
    public string Payload { get; init; } = string.Empty;

    /// <summary>Set when the message has been successfully processed.</summary>
    public DateTime? ProcessedOnUtc { get; set; }

    /// <summary>Number of processing attempts so far.</summary>
    public int AttemptCount { get; set; }

    /// <summary>Earliest UTC time the processor should retry (exponential backoff).</summary>
    public DateTime? NextAttemptOnUtc { get; set; }

    /// <summary>Last error message, if any.</summary>
    public string? Error { get; set; }
}
