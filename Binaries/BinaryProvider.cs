using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using FFMpegCore.Extensions.Downloader.Enums;

namespace SonarrStreamline.Binaries;

public class BinaryProvider(BinaryDetector binaryDetector)
{
    private readonly string _binaryDirectory = Directory.GetCurrentDirectory();

    public async Task<bool> AreBinariesAvailable()
    {
        if (!await binaryDetector.HasFfProbeBinaryInPath())
        {
            return false;
        }
        if (!await binaryDetector.HasFfMpegBinaryInPath())
        {
            return false;
        }

        return true;
    }

    public async Task DownloadBinaries()
    {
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