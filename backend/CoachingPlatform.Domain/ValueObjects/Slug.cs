using System.Text.RegularExpressions;
using CoachingPlatform.Domain.Exceptions;

namespace CoachingPlatform.Domain.ValueObjects;

/// <summary>
/// A valid subdomain slug: lowercase alphanumeric + hyphens, 3-63 chars, no leading/trailing hyphen.
/// Used as the per-coach subdomain identifier (e.g. "john-doe" → john-doe.platform.com).
/// </summary>
public partial record Slug
{
    private static readonly Regex _valid = new(@"^[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$", RegexOptions.Compiled);

    public string Value { get; }

    public Slug(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !_valid.IsMatch(value))
            throw new InvalidSlugException(value ?? string.Empty);
        Value = value.ToLowerInvariant();
    }

    public override string ToString() => Value;
}
