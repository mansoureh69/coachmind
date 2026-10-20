namespace CoachingPlatform.Application.Interfaces;

public record MuxUploadResult(string UploadId, string UploadUrl);
public record MuxAssetInfo(string AssetId, string PlaybackId, string Status);

public interface IMuxService
{
    Task<MuxUploadResult> CreateDirectUploadAsync(CancellationToken ct = default);
    Task<MuxAssetInfo> GetAssetAsync(string assetId, CancellationToken ct = default);
    Task DeleteAssetAsync(string assetId, CancellationToken ct = default);
}
