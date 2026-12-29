namespace PebbleQuizGarden.Models;

public class Surah
{
    public int Number { get; set; }
    public string ArabicName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

/// <summary>A short surah with its verses, and its meaning verse by verse in ms, en and id</summary>
public class ShortSurah : Surah
{
    public List<string> Verses { get; set; } = new();
    public Dictionary<string, List<string>> Meaning { get; set; } = new();
}
