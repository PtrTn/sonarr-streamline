namespace Core;

public static class SubtitleFileFinder
{
    private static readonly HashSet<string> SubtitleExtensions =
    [
        ".srt",
        ".ass",
        ".ssa",
        ".vtt"
    ];

    public static IEnumerable<string> Find(string videoPath, string directory)
    {
        var basename = Path.GetFileNameWithoutExtension(videoPath);
        
        var directoryInfo = new DirectoryInfo(directory);
        return directoryInfo.GetFiles()
            .Where(f => SubtitleExtensions.Contains(f.Extension.ToLowerInvariant()))
            .Where(f =>
                Path.GetFileNameWithoutExtension(f.Name).StartsWith(basename, StringComparison.OrdinalIgnoreCase)
                )
            .Select(f => f.FullName);
    }
}