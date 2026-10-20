using System.Text.RegularExpressions;
using CoachingPlatform.Domain.Exceptions;

namespace CoachingPlatform.Domain.ValueObjects;

public partial record Email
{
    public string Value { get; }

    public Email(string value)
    {
        var normalised = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalised) || !EmailRegex().IsMatch(normalised))
            throw new InvalidEmailException(value ?? string.Empty);
        Value = normalised.ToLowerInvariant();
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public override string ToString() => Value;
}
