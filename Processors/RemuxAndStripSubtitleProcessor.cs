using FFMpegCore;
using SonarrStreamline.Loggers;

namespace SonarrStreamline.Processors;

public class RemuxAndStripSubtitleProcessor(ConsoleLogger logger)
{
    public async Task RemuxAndStripSubtitles(string inputVideoFile)
    {
        logger.Log("Recreating temporary remuxed video without subtitles");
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

        logger.Log("Overwriting original video by remuxed video without subtitles");
        File.Move(outputVideoPath, inputVideoFile, true);
        logger.Log($"Remuxed video without subtitles stored in \"{inputVideoFile}\"");
    }
}