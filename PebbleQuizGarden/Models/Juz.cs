namespace PebbleQuizGarden.Models;

public class Juz
{
    public int Number { get; set; }
    public List<JuzPart> Parts { get; set; } = new();
}

/// <summary>The verses of one surah that are in a juz</summary>
public class JuzPart
{
    public int Surah { get; set; }
    public int From { get; set; }
    public int To { get; set; }
}
