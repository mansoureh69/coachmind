using CoachingPlatform.Domain.Common;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Domain.Entities;

/// <summary>
/// A self-paced course owned by a coach tenant.
/// Videos are stored on Mux; files on Cloudflare R2.
/// </summary>
public sealed class Course : AggregateRoot, IAuditable, ISoftDeletable
{
    public TenantId TenantId { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public Money Price { get; private set; } = null!;
    public bool IsPublished { get; private set; }
    public string? ThumbnailUrl { get; private set; }

    // ── Soft Delete ──
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public void MarkAsDeleted() { IsDeleted = true; DeletedAtUtc = DateTime.UtcNow; }

    private Course() { }

    public static Course Create(TenantId tenantId, string title, Money price, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        return new Course
        {
            TenantId = tenantId,
            Title = title,
            Description = description,
            Price = price,
            IsPublished = false
        };
    }

    public void Publish() => IsPublished = true;
    public void Unpublish() => IsPublished = false;
    public void UpdateDetails(string title, string? description, Money price, string? thumbnailUrl)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));
        Title = title;
        Description = description;
        Price = price;
        ThumbnailUrl = thumbnailUrl;
    }
}
