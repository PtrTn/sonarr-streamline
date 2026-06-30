// See https://aka.ms/new-console-template for more information

using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using FFMpegCore.Extensions.Downloader.Enums;
using SonarrStreamline;

Console.WriteLine("Hello, World!");

var options = new FFOptions
{
    BinaryFolder = Directory.GetCurrentDirectory()
};
var successList = await FFMpegDownloader.DownloadBinaries(FFMpegVersions.LatestAvailable, FFMpegBinaries.FFMpeg | FFMpegBinaries.FFProbe, options);
if (successList.Count != 2)
{
    throw new Exception("Unable to download binaries");
}

var videoPath = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName + "/test.mkv";
if (!File.Exists(videoPath)) {
    throw new Exception($"Video file does not exist in \"{videoPath}\"");
}

var response = await Ffmpeg.RunFfprobeAsync(videoPath);
Console.Write(response);