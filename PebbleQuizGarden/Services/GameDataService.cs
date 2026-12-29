using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Models;

namespace PebbleQuizGarden.Services
{
    /// <summary>
    /// Turns the files in the Data folder into the one JSON document that wwwroot/js reads.
    /// The property names here must stay the same as in the scripts.
    /// </summary>
    public class GameDataService
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            // Keeps Arabic, Chinese and other letters readable and the download small
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private const string CacheKey = "GameData";

        private readonly GameFiles _files;
        private readonly QuestionService _questionService;
        private readonly IMemoryCache _cache;
        private readonly IWebHostEnvironment _environment;

        public GameDataService(GameFiles files, QuestionService questionService, IMemoryCache cache, IWebHostEnvironment environment)
        {
            _files = files;
            _questionService = questionService;
            _cache = cache;
            _environment = environment;
        }

        /// <summary>
        /// While you develop, everything is read again each time, so a changed file shows after a page refresh.
        /// On a live website it is kept until a question changes.
        /// </summary>
        public string GetJson()
        {
            return _environment.IsDevelopment() ? Build() : _cache.GetOrCreate(CacheKey, _ => Build())!;
        }

        /// <summary>Call this after a question changes</summary>
        public void Refresh()
        {
            _cache.Remove(CacheKey);
        }

        private string Build()
        {
            var pictures = _files.Pictures;
            var shortSurahs = _files.ShortSurahs;
            var recitation = _files.Recitation;
            var original = _files.Questions;

            var game = new
            {
                ui = _files.Texts,
                q = ForScripts(_questionService.GetAll()),

                // Jawi borrows the Malay voices. The scripts match the two languages by the questions that the voices were made from.
                clips = ForScripts(original.Where(l => l.Key is "ms" or "jawi").ToDictionary(l => l.Key, l => l.Value)),
                icons = pictures.Names,
                rows = pictures.Rows,
                quran = shortSurahs.Select(s => new object[] { s.Number, s.ArabicName, s.Name, s.Verses }),
                recite = new { by = recitation.Reciter, files = recitation.Surahs },
                mean = new[] { "ms", "en", "id" }.ToDictionary(
                    language => language,
                    language => shortSurahs.Select(s => s.Meaning[language])),
                iq = _files.Iqra.Select(level => level.Select(page => new object[]
                {
                    page.HowTo["ms"], page.HowTo["en"], page.HowTo["id"],
                    page.Cells.Select(cell => new[] { cell.Arabic, cell.Sound })
                })),
                juz = _files.Juz.Select(juz => juz.Parts.Select(part => new[] { part.Surah, part.From, part.To })),
                surahs = _files.Surahs.Select(s => new[] { s.ArabicName, s.Name })
            };

            return JsonSerializer.Serialize(game, Options);
        }

        private static Dictionary<string, Dictionary<string, IEnumerable<string[]>>> ForScripts(
            Dictionary<string, Dictionary<string, List<Question>>> questions)
        {
            return questions.ToDictionary(
                language => language.Key,
                language => language.Value.ToDictionary(
                    topic => topic.Key,
                    topic => topic.Value.Select(q => new[]
                    {
                        q.Level.ToString(), q.Text, q.Picture, q.Answer, q.Wrong1, q.Wrong2, q.Wrong3, q.Fact
                    })));
        }
    }
}
