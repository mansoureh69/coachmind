namespace CoachingPlatform.Domain.Exceptions;

public sealed class InvalidSlugException(string slug)
    : DomainException($"'{slug}' is not a valid subdomain slug. Use lowercase letters, digits and hyphens (3-63 chars).");
