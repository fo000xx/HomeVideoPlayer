using HomeVideoPlayer.WebApi.Data;
using HomeVideoPlayer.WebApi.Features.VideoIngestion;
using HomeVideoPlayer.WebApi.Features.Videos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HomeVideoPlayer.WebApi.Features.Videos.GetVideoStream;

public sealed class GetVideoStreamHandler(
    AppDbContext dbContext,
    IOptions<VideoIngestionOptions> ingestionOptions,
    ILogger<GetVideoStreamHandler> logger
)
{
    public async Task<string?> HandleAsync(int videoId, CancellationToken cancellationToken)
    {
        var video = await dbContext
            .Videos.AsNoTracking()
            .Where(item => item.VideoId == videoId)
            .Select(item => new { item.StoragePath })
            .SingleOrDefaultAsync(cancellationToken);

        if (video is null)
        {
            return null;
        }

        var filePath = VideoStoragePathResolver.Resolve(
            ingestionOptions.Value.LongTermStorage,
            video.StoragePath,
            out var failureReason
        );
        if (filePath is null)
        {
            logger.LogWarning(
                "Video {VideoId} cannot be served: {FailureReason}",
                videoId,
                failureReason
            );
            return null;
        }

        return filePath;
    }
}
