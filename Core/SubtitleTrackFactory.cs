namespace Core;

public class SubtitleTrackFactory
{
    public IEnumerable<SubtitleTrack> CreateSubtitleTracks(IEnumerable<string> subtitleFilePaths)
    {
        var subtitleTracks = new List<SubtitleTrack>();
        foreach (var subtitleFilePath in subtitleFilePaths)
        {
            var track = Create(subtitleFilePath);
            if (track == null)
            {
                continue;
            }
            subtitleTracks.Add(track);
        }
        
        return subtitleTracks;
    }
    
    private SubtitleTrack? Create(string subtitleFilePath)
    {
        var language = LanguageDetector.Detect(subtitleFilePath);
        if (language == null)
        {
            return null;
        }
        
        return new SubtitleTrack(subtitleFilePath, language);
    }
}