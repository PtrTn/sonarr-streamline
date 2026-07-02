namespace SonarrStreamline;

using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using FFMpegCore.Extensions.Downloader.Enums;

public class App
{
    public async Task<int> Run()
    {
        Console.WriteLine("Verifying input video file");
        var inputVideoFile = Environment.GetEnvironmentVariable("sonarr_episodefile_path");
        if (!File.Exists(inputVideoFile)) {
            throw new Exception($"Video file does not exist in \"{inputVideoFile}\"");
        }

        Console.WriteLine("Starting subtitle extraction");
        var binaryFolder = Directory.GetCurrentDirectory();
        if (!File.Exists(binaryFolder + Path.DirectorySeparatorChar + "ffmpeg.exe") || !File.Exists(binaryFolder + Path.DirectorySeparatorChar + "ffprobe.exe"))
        {
            Console.WriteLine("Downloading ffmpeg and ffprobe binaries");
            var options = new FFOptions
            {
                BinaryFolder = binaryFolder
            };
            var successList = await FFMpegDownloader.DownloadBinaries(FFMpegVersions.LatestAvailable, FFMpegBinaries.FFMpeg | FFMpegBinaries.FFProbe, options);
            if (successList.Count != 2)
            {
                throw new Exception("Unable to download binaries");
            }
        }

        Console.WriteLine("Checking video for subtitles");
        var videoInfo = await FFProbe.AnalyseAsync(inputVideoFile);
        var subtitleStreams = videoInfo.SubtitleStreams;
        if (subtitleStreams.Count > 0)
        {
            var strippableCodecs = new[]{ "subrip", "ass", "ssa", "webvtt" };
            var stream = subtitleStreams.SingleOrDefault(o => strippableCodecs.Contains(o.CodecName));
            if (stream == null)
            {
                throw new Exception("No strippable subtitle stream found");
            }

            Console.WriteLine($"Selected subtitle stream \"{stream.CodecName}\"");

            Console.WriteLine("Extracting subtitles from video");
            var outputSubtitlePath = Path.GetDirectoryName(inputVideoFile) + Path.DirectorySeparatorChar + Path.GetFileNameWithoutExtension(inputVideoFile) + ".en.srt";
            var extractSrtResult = await FFMpegArguments.FromFileInput(inputVideoFile)
                .OutputToFile(outputSubtitlePath, true, options => options
                    .WithCustomArgument("-map 0:" + stream.Index)
                )
                .ProcessAsynchronously();
            if (!extractSrtResult) {
                throw new Exception("Unable to extract subtitles from video"); 
            }
            Console.WriteLine($"Extracted subtitles to \"{outputSubtitlePath}\"");
        }
        else
        {
            Console.WriteLine("No subtitles found, continuing without extracting them");
        }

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