using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using FFMpegCore.Extensions.Downloader.Enums;

namespace SonarrStreamline.Binaries;

public class BinaryProvider(ISystemBinaryDetector systemBinaryDetector)
{
    private readonly string _binaryDirectory = Directory.GetCurrentDirectory();

    public async Task<bool> AreBinariesAvailable()
    {
        if (!await systemBinaryDetector.HasFfProbeBinaryInPath())
        {
            return false;
        }
        if (!await systemBinaryDetector.HasFfMpegBinaryInPath())
        {
            return false;
        }

        return true;
    }

    public async Task DownloadBinaries()
    {
        var ffmpegWindowsPath = _binaryDirectory + Path.DirectorySeparatorChar + "ffmpeg.exe";
        var ffprobeWindowsPath = _binaryDirectory + Path.DirectorySeparatorChar + "ffprobe.exe";
        
        if (File.Exists(ffmpegWindowsPath) && File.Exists(ffprobeWindowsPath))
        {
            // Todo: log using injected ConsoleLineLogger
            return;
        }
        
        var options = new FFOptions
        {
            BinaryFolder = _binaryDirectory
        };
        var successList = await FFMpegDownloader.DownloadBinaries(FFMpegVersions.LatestAvailable, FFMpegBinaries.FFMpeg | FFMpegBinaries.FFProbe, options);
        if (successList.Count != 2)
        {
            throw new Exception("Unable to download binaries");
        }
    }
}