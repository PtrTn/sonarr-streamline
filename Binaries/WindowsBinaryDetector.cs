using System.Diagnostics;
using SonarrStreamline.Platform;

namespace SonarrStreamline.Binaries;

public class WindowsBinaryDetector: ISystemBinaryDetector, IWindowsPlatform
{
    public async Task<bool> HasFfProbeBinaryInPath()
    {
        return await CanProcessRunWithoutError("ffprobe.exe", "-version");
    }

    public async Task<bool> HasFfMpegBinaryInPath()
    {
        return await CanProcessRunWithoutError("ffmpeg.exe", "-version");
    }

    private static async Task<bool> CanProcessRunWithoutError(string processName, string arguments)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(processName, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });

            await process!.WaitForExitAsync();
            
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}