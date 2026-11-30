using HomeVideoPlayer.WebApi.Data;
using HomeVideoPlayer.WebApi.Features.VideoIngestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HomeVideoPlayer.WebApi.Features.Videos.GetVideoThumbnail;

public sealed class GetVideoThumbnailHandler(
    AppDbContext dbContext,
    IOptions<VideoIngestionOptions> ingestionOptions,
    ILogger<GetVideoThumbnailHandler> logger
)
{
    public async Task<string?> HandleAsync(int videoId, CancellationToken cancellationToken)
    {
        var thumbnailPath = await dbContext
            .Videos.AsNoTracking()
            .Where(item => item.VideoId == videoId)
            .Select(item => item.ThumbnailPath)
            .SingleOrDefaultAsync(cancellationToken);

        if (thumbnailPath is null)
        {
            return null;
        }

        var filePath = VideoStoragePathResolver.Resolve(
            ingestionOptions.Value.LongTermStorage,
            thumbnailPath,
            out var failureReason
        );
        if (filePath is null)
        {
            logger.LogWarning(
                "Thumbnail for video {VideoId} cannot be served: {FailureReason}",
                videoId,
                failureReason
            );
            return null;
        }

        return filePath;
    }
}
