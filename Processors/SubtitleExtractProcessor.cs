using FFMpegCore;
using SonarrStreamline.Loggers;

namespace SonarrStreamline.Processors;

public class SubtitleExtractProcessor(ConsoleLogger logger)
{
    public async Task ExtractSubtitles(string inputVideoFile)
    {
        logger.Log("Checking video for subtitles");
        
        var videoInfo = await FFProbe.AnalyseAsync(inputVideoFile);
        var subtitleStreams = videoInfo.SubtitleStreams;
        if (subtitleStreams.Count == 0)
        {
            logger.Log("No subtitles found, proceeding to remuxing without subtitle extraction");
            return;
        }

        var strippableCodecs = new[]{ "subrip", "ass", "ssa", "webvtt" };
        var stream = subtitleStreams.SingleOrDefault(o => strippableCodecs.Contains(o.CodecName));
        if (stream == null)
        {
            logger.Log("No strippable subtitle stream found, proceeding to remuxing without subtitle extraction");
            return;
        }

        logger.Log($"Extracting subtitle stream \"{stream.CodecName}\" from video");
        var outputSubtitlePath = Path.GetDirectoryName(inputVideoFile) + Path.DirectorySeparatorChar + Path.GetFileNameWithoutExtension(inputVideoFile) + ".en.srt";
        var extractSrtResult = await FFMpegArguments.FromFileInput(inputVideoFile)
            .OutputToFile(outputSubtitlePath, true, options => options
                .WithCustomArgument("-map 0:" + stream.Index)
            )
            .ProcessAsynchronously();
        if (!extractSrtResult) {
            throw new Exception("Unable to extract subtitles from video"); 
        }
        logger.Log($"Extracted subtitles to \"{outputSubtitlePath}\"");
    }
}