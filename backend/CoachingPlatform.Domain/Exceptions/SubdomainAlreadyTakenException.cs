namespace CoachingPlatform.Domain.Exceptions;

public sealed class SubdomainAlreadyTakenException(string slug)
    : DomainException($"The subdomain '{slug}' is already taken.");
