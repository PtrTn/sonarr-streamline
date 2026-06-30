using System.Diagnostics;

namespace SonarrStreamline;

public class Ffmpeg
{
    public static async Task<string> RunFfprobeAsync(string input)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "ffprobe",
            Arguments = $"-v quiet -print_format json -show_streams -select_streams s \"{input}\"",
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        // await process.WaitForExitAsync();
        
        return await process.StandardOutput.ReadToEndAsync();
    }
    
    public static async Task<int> RunFfmpegAsync(string input, string output)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = $"-Y -i \"{input}\" --map 0:1 \"{output}\"",
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        await process.WaitForExitAsync();
        
        return process.ExitCode;
    }
}