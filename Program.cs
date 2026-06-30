// See https://aka.ms/new-console-template for more information

using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using FFMpegCore.Extensions.Downloader.Enums;

Console.WriteLine("Starting subtitle extraction");
var binaryFolder = Directory.GetCurrentDirectory();
if (!File.Exists(binaryFolder + "\\ffmpeg.exe") || !File.Exists(binaryFolder + "\\ffprobe.exe"))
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

Console.WriteLine("Verifying input video file");
var rootPath = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName;
var inputVideoPath = rootPath + "/test.mkv";
if (!File.Exists(inputVideoPath)) {
    throw new Exception($"Video file does not exist in \"{inputVideoPath}\"");
}

Console.WriteLine("Checking video for subtitles");
var videoInfo = await FFProbe.AnalyseAsync(inputVideoPath);
var subtitleStreams = videoInfo.SubtitleStreams;
if (subtitleStreams.Count == 0)
{
    return 0;
}

var strippableCodecs = new[]{ "subrip", "ass", "ssa", "webvtt" };
var stream = subtitleStreams.SingleOrDefault(o => strippableCodecs.Contains(o.CodecName));
if (stream == null)
{
    throw new Exception("No strippable subtitle stream found");
}

Console.WriteLine($"Selected subtitle stream \"{stream.CodecName}\"");

Console.WriteLine("Extracting subtitles from video");
var outputSubtitlePath = rootPath + "/test-output.en.srt";
var extractSrtResult = await FFMpegArguments.FromFileInput(inputVideoPath)
    .OutputToFile(outputSubtitlePath, true, options => options
        .WithCustomArgument("-map 0:" + stream.Index)
    )
    .ProcessAsynchronously();
if (!extractSrtResult) {
    throw new Exception("Unable to extract subtitles from video"); 
}

Console.WriteLine("Recreating remuxed video without subtitles");
var outputVideoPath = rootPath + "/test-output.mkv";
var stripVideoResult = await FFMpegArguments
    .FromFileInput(inputVideoPath, true, options => options
        .WithCustomArgument("-fflags +genpts"))
    .OutputToFile(outputVideoPath, true, options => options
        .WithCustomArgument("-map 0 -map -0:s -c copy"))
    .ProcessAsynchronously();
if (!stripVideoResult) {
    throw new Exception("Unable to recreate remuxed video without subtitles"); 
}

return 0;