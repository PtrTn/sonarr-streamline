using Core.Binaries;
using Core.Processors;

namespace Core;

public class SubtitleExtraction(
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