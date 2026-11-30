namespace HomeVideoPlayer.WebApi.Features.Videos;

internal static class VideoStoragePathResolver
{
    public static string? Resolve(string storageRoot, string? storedPath, out string failureReason)
    {
        if (string.IsNullOrWhiteSpace(storedPath) || Path.IsPathRooted(storedPath))
        {
            failureReason = "The stored path is invalid.";
            return null;
        }

        storageRoot = Path.GetFullPath(storageRoot);
        var filePath = Path.GetFullPath(Path.Combine(storageRoot, storedPath));
        var relativePath = Path.GetRelativePath(storageRoot, filePath);
        if (
            Path.IsPathRooted(relativePath)
            || relativePath == ".."
            || relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
        )
        {
            failureReason = "The stored path resolves outside the media storage directory.";
            return null;
        }

        var currentPath = storageRoot;
        foreach (
            var pathSegment in relativePath.Split(
                Path.DirectorySeparatorChar,
                StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            currentPath = Path.Combine(currentPath, pathSegment);
            if (
                (File.Exists(currentPath) || Directory.Exists(currentPath))
                && (File.GetAttributes(currentPath) & FileAttributes.ReparsePoint) != 0
            )
            {
                failureReason = "The stored path resolves through a symbolic link.";
                return null;
            }
        }

        if (!File.Exists(filePath))
        {
            failureReason = "The stored file was not found.";
            return null;
        }

        failureReason = string.Empty;
        return filePath;
    }
}
