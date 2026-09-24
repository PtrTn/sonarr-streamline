using Core.Binaries;

namespace Core;

public class SubtitleMerging(
    BinaryProvider binaryProvider,
    SubtitleTrackFactory subtitleTrackFactory
)
{
    public async Task<int> Run(string[] args)
    {
        var videoPath = args[0];
        if (!File.Exists(videoPath))
        {
            Console.WriteLine("Video file not found");
            return -1;
        }
        if (Path.GetExtension(videoPath) != ".mkv")
        {
            Console.WriteLine("Only MKV files are supported");
            return -1;
        }
        var directory = Path.GetDirectoryName(videoPath);
        if (directory == null)
        {
            throw new Exception("Cant find directory containing video file");
        }

        var subtitlesFiles = SubtitleFileFinder.Find(videoPath, directory);
        if (subtitlesFiles.Count() == 0)
        {
            Console.WriteLine("No subtitles found");
            return -1;
        }
        Console.WriteLine($"Found {subtitlesFiles.Count()} subtitles");
        
        var subtitleTracks = subtitleTrackFactory.CreateSubtitleTracks(subtitlesFiles);
        Console.WriteLine($"Found {subtitleTracks.Count()} subtitle tracks");

        var muxedVideoPath = Path.Combine(
            directory,
            $"{Path.GetFileNameWithoutExtension(videoPath)}.muxed.mkv"
        );

        if (!await binaryProvider.AreBinariesAvailable())
        {
            Console.WriteLine("Binaries for ffprobe and ffmpeg not found on system, downloading them instead");
            await binaryProvider.DownloadBinaries();
        }
        
        Console.WriteLine("Muxing subtitles into video file");
        await Muxer.MuxAsync(videoPath, muxedVideoPath, subtitleTracks);

        Console.WriteLine($"Done muxing subtitles into video file: {muxedVideoPath}");
        
        return 0;
    }
}