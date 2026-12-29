namespace PebbleQuizGarden.Models;

/// <summary>
/// Recitations that come with the game, for example wwwroot/quran/1.mp3 for surah 1.
/// Empty until you have a reciter's written permission.
/// </summary>
public class Recitation
{
    public string Reciter { get; set; } = string.Empty;
    public List<int> Surahs { get; set; } = new();
}
