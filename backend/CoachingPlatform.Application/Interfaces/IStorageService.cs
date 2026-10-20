namespace CoachingPlatform.Application.Interfaces;

public interface IStorageService
{
    /// <summary>Generates a pre-signed upload URL for Cloudflare R2.</summary>
    Task<string> GenerateUploadUrlAsync(string objectKey, string contentType, TimeSpan expiry, CancellationToken ct = default);

    /// <summary>Returns the public CDN URL for a stored object.</summary>
    string GetPublicUrl(string objectKey);

    Task DeleteAsync(string objectKey, CancellationToken ct = default);
}
