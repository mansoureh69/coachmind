namespace CoachingPlatform.Domain.Exceptions;

public sealed class InvalidSessionStateException(string action, string currentStatus)
    : DomainException($"Cannot {action}: session is in '{currentStatus}' state.");
