using System.Text.Json;
using PebbleQuizGarden.Models;

namespace PebbleQuizGarden.Data;

/// <summary>Reads the JSON files in the Data folder</summary>
public class GameFiles
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private readonly string _folder;

    public GameFiles(IWebHostEnvironment environment)
    {
        _folder = Path.Combine(environment.ContentRootPath, "Data");
    }

    /// <summary>The questions that come with the game, by language, then by topic</summary>
    public Dictionary<string, Dictionary<string, List<Question>>> Questions =>
        ReadFolder<Dictionary<string, List<Question>>>("Questions");

    /// <summary>Buttons and messages by language, then by key</summary>
    public Dictionary<string, Dictionary<string, string>> Texts =>
        ReadFolder<Dictionary<string, string>>("Texts");

    public PictureSheet Pictures => Read<PictureSheet>("pictures.json");

    public List<Surah> Surahs => Read<List<Surah>>("Quran", "surahs.json");

    public List<Juz> Juz => Read<List<Juz>>("Quran", "juz.json");

    public List<ShortSurah> ShortSurahs => Read<List<ShortSurah>>("Quran", "short-surahs.json");

    public Recitation Recitation => Read<Recitation>("Quran", "recitation.json");

    /// <summary>Iqra 1 to 6, each with its pages</summary>
    public List<List<IqraPage>> Iqra =>
        Enumerable.Range(1, 6).Select(level => Read<List<IqraPage>>("Iqra", $"iqra-{level}.json")).ToList();

    private T Read<T>(params string[] path)
    {
        var file = Path.Combine(path.Prepend(_folder).ToArray());

        try
        {
            using var stream = File.OpenRead(file);
            return JsonSerializer.Deserialize<T>(stream, Options)
                ?? throw new InvalidDataException("The file is empty.");
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException)
        {
            // Name the file, so that a typing mistake is easy to find
            throw new InvalidDataException($"Please check {file}. {ex.Message}", ex);
        }
    }

    /// <summary>Reads one file for each language; the file name is the language code</summary>
    private Dictionary<string, T> ReadFolder<T>(string folder)
    {
        return Directory.GetFiles(Path.Combine(_folder, folder), "*.json")
            .Select(Path.GetFileName)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToDictionary(name => Path.GetFileNameWithoutExtension(name)!, name => Read<T>(folder, name!));
    }
}
