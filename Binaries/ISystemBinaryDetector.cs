namespace SonarrStreamline.Binaries;

public interface ISystemBinaryDetector
{
    public Task<bool> HasFfProbeBinaryInPath();
    
    public Task<bool> HasFfMpegBinaryInPath();
}