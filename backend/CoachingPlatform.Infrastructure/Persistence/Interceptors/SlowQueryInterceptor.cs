using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CoachingPlatform.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Logs a warning for any database command that exceeds the threshold.
/// </summary>
public sealed class SlowQueryInterceptor(ILogger<SlowQueryInterceptor> logger)
    : DbCommandInterceptor
{
    private const int ThresholdMs = 500;

    public override DbDataReader ReaderExecuted(
        System.Data.Common.DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        LogIfSlow(command, eventData.Duration);
        return base.ReaderExecuted(command, eventData, result);
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        System.Data.Common.DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData.Duration);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void LogIfSlow(System.Data.Common.DbCommand command, TimeSpan duration)
    {
        if (duration.TotalMilliseconds > ThresholdMs)
            logger.LogWarning(
                "Slow query detected ({ElapsedMs}ms): {CommandText}",
                (int)duration.TotalMilliseconds,
                command.CommandText[..Math.Min(500, command.CommandText.Length)]);
    }
}
