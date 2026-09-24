using Core.Binaries;

namespace Core;

public class VideoMuxing(
    BinaryProvider binaryProvider,
    FileRenamer fileRenamer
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

        var muxedVideoPath = Path.Combine(
            directory,
            $"{Path.GetFileNameWithoutExtension(videoPath)}.muxed.mkv"
        );

        if (!await binaryProvider.AreBinariesAvailable())
        {
            Console.WriteLine("Binaries for ffprobe and ffmpeg not found on system, downloading them instead");
            await binaryProvider.DownloadBinaries();
        }
        
        Console.WriteLine("Muxing video file");
        
        await Muxer.MuxAsync(videoPath, muxedVideoPath);

        Console.WriteLine($"Done muxing video file: {muxedVideoPath}");

        fileRenamer.RenameAndOverwrite(muxedVideoPath, videoPath);
        
        Console.WriteLine($"Replaced original video file at: {videoPath} with muxed file");
        
        return 0;
    }
}