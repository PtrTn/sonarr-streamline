namespace Core;

public static class LanguageDetector
{
    private static readonly Dictionary<string, string> LanguageMapping =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] = "eng",
            ["eng"] = "eng",
            ["english"] = "eng",
            ["nl"] = "nld",
            ["nld"] = "nld",
            ["dut"] = "nld",
            ["dutch"] = "nld",
        };

    public static string? Detect(string filename)
    {
        var tokens = filename.Split('.', '-', '_');

        foreach (var token in tokens)
        {
            if (LanguageMapping.TryGetValue(token, out var language))
                return language;
        }

        return null;
    }
}