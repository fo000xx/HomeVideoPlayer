namespace HomeVideoPlayer.WebApi.Features.Videos.GetVideoThumbnail;

public static class GetVideoThumbnailEndpoint
{
    public static IEndpointRouteBuilder MapGetVideoThumbnailEndpoint(
        this IEndpointRouteBuilder endpoints
    )
    {
        endpoints
            .MapGet(
                "/api/videos/{videoId:int}/thumbnail",
                async (
                    int videoId,
                    GetVideoThumbnailHandler handler,
                    CancellationToken cancellationToken
                ) =>
                {
                    var filePath = await handler.HandleAsync(videoId, cancellationToken);
                    return filePath is null
                        ? Results.NotFound()
                        : Results.File(filePath, "image/jpeg");
                }
            )
            .WithName("GetVideoThumbnail")
            .WithSummary("Get a video thumbnail")
            .WithDescription("Returns the JPEG thumbnail for a video.")
            .Produces(StatusCodes.Status200OK, contentType: "image/jpeg")
            .Produces(StatusCodes.Status404NotFound);

        return endpoints;
    }
}
