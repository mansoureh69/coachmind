namespace CoachingPlatform.Domain.Exceptions;

public sealed class InvalidCoachStateException(string action, string currentStatus)
    : DomainException($"Cannot {action}: coach account is in '{currentStatus}' state.");
