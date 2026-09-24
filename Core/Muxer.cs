namespace Core;

using FFMpegCore;

public static class Muxer
{
    public static async Task MuxAsync(
        string originalVideoPath,
        string muxedVideoPath
    )
    {
        var arguments = FFMpegArguments.FromFileInput(originalVideoPath);
        await arguments
            .OutputToFile(muxedVideoPath, true, options =>
            {
                options.WithCustomArgument("-map 0");
                options.WithCustomArgument("-c copy");
            })
            .ProcessAsynchronously();
    }
        
    public static async Task MuxAsync(
        string originalVideoPath,
        string muxedVideoPath,
        IEnumerable<SubtitleTrack> subtitleTracks)
    {
        var arguments = FFMpegArguments.FromFileInput(originalVideoPath);

        foreach (var subtitleTrack in subtitleTracks)
        {
            arguments = arguments.AddFileInput(subtitleTrack.FilePath);
        }

        await arguments
            .OutputToFile(muxedVideoPath, true, options =>
            {
                options.WithCustomArgument("-map 0");
                
                for (int i = 0; i < subtitleTracks.Count(); i++)
                {
                    options.WithCustomArgument($"-map {i + 1}:0");
                }
                
                options.WithCustomArgument("-c copy");
                options.WithCustomArgument("-c:s srt");

                for (int i = 0; i < subtitleTracks.Count(); i++)
                {
                    var sub = subtitleTracks.ElementAt(i);
                    options.WithCustomArgument($"-metadata:s:s:{i} language={sub.Language}");
                }
            })
            .ProcessAsynchronously();
    }
}