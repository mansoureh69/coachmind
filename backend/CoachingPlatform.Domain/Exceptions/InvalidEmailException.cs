namespace CoachingPlatform.Domain.Exceptions;

public sealed class InvalidEmailException(string email)
    : DomainException($"'{email}' is not a valid e-mail address.");
