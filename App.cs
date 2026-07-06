using SonarrStreamline.Binaries;
using SonarrStreamline.Processors;

namespace SonarrStreamline;

public class App(
    BinaryProvider binaryProvider,
    SubtitleExtractProcessor subtitleExtractProcessor,
    RemuxAndStripSubtitleProcessor remuxAndStripSubtitleProcessor
)
{
    public async Task<int> Run()
    {
        Console.WriteLine("Verifying input video file");
        var inputVideoFile = Environment.GetEnvironmentVariable("sonarr_episodefile_path");
        if (string.IsNullOrEmpty(inputVideoFile) || !File.Exists(inputVideoFile)) {
            throw new Exception($"Video file does not exist in \"{inputVideoFile}\"");
        }

        if (!await binaryProvider.AreBinariesAvailable())
        {
            Console.WriteLine("Binaries for ffprobe and ffmpeg not found on system, downloading them instead");
            await binaryProvider.DownloadBinaries();
        }

        await subtitleExtractProcessor.ExtractSubtitles(inputVideoFile);

        await remuxAndStripSubtitleProcessor.RemuxAndStripSubtitles(inputVideoFile);

        return 0;
    }
}