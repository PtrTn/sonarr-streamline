using SonarrStreamline.Binaries;
using SonarrStreamline.Processors;

namespace SonarrStreamline;

using FFMpegCore;

public class App(BinaryProvider binaryProvider, SubtitleExtractProcessor subtitleExtractProcessor)
{
    public async Task<int> Run()
    {
        Console.WriteLine("Verifying input video file");
        var inputVideoFile = Environment.GetEnvironmentVariable("sonarr_episodefile_path");
        if (!File.Exists(inputVideoFile)) {
            throw new Exception($"Video file does not exist in \"{inputVideoFile}\"");
        }

        if (!await binaryProvider.AreBinariesAvailable())
        {
            Console.WriteLine("Binaries for ffprobe and ffmpeg not found on system, downloading them instead");
            await binaryProvider.DownloadBinaries();
        }

        Console.WriteLine("Checking video for subtitles");
        await subtitleExtractProcessor.ExtractSubtitles(inputVideoFile);

        Console.WriteLine("Recreating temporary remuxed video without subtitles");
        var outputVideoPath = Path.GetDirectoryName(inputVideoFile) + Path.DirectorySeparatorChar + "temp_" + Path.GetFileName(inputVideoFile);
        var stripVideoResult = await FFMpegArguments
            .FromFileInput(inputVideoFile, true, options => options
                .WithCustomArgument("-fflags +genpts"))
            .OutputToFile(outputVideoPath, true, options => options
                .WithCustomArgument("-map 0 -map -0:s -c copy"))
            .ProcessAsynchronously();
        if (!stripVideoResult) {
            throw new Exception("Unable to recreate remuxed video without subtitles"); 
        }

        Console.WriteLine("Overwriting original video by remuxed video without subtitles");
        File.Move(outputVideoPath, inputVideoFile, true);
        Console.WriteLine($"Remuxed video without subtitles stored in \"{inputVideoFile}\"");

        return 0;
    }
}