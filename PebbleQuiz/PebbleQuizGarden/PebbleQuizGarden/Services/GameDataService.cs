using System.Text.Encodings.Web;
using System.Text.Json;
using PebbleQuizGarden.Data;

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

        private readonly AppDataContext _context;
        private readonly bool _reloadEveryTime;
        private readonly Lazy<string> _saved;

        public GameDataService(AppDataContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _reloadEveryTime = environment.IsDevelopment();
            _saved = new Lazy<string>(Build, LazyThreadSafetyMode.PublicationOnly);
        }

        /// <summary>
        /// While you develop, the files are read again each time, so a changed question shows after a page refresh.
        /// On a live website they are read once.
        /// </summary>
        public string GetJson()
        {
            return _reloadEveryTime ? Build() : _saved.Value;
        }

        private string Build()
        {
            var pictures = _context.Pictures;
            var shortSurahs = _context.ShortSurahs;
            var recitation = _context.Recitation;

            var game = new
            {
                ui = _context.Texts,
                q = _context.Questions.ToDictionary(
                    language => language.Key,
                    language => language.Value.ToDictionary(
                        topic => topic.Key,
                        topic => topic.Value.Select(q => new[]
                        {
                            q.Level.ToString(), q.Text, q.Picture, q.Answer, q.Wrong[0], q.Wrong[1], q.Wrong[2], q.Fact
                        }))),
                icons = pictures.Names,
                rows = pictures.Rows,
                quran = shortSurahs.Select(s => new object[] { s.Number, s.ArabicName, s.Name, s.Verses }),
                recite = new { by = recitation.Reciter, files = recitation.Surahs },
                mean = new[] { "ms", "en", "id" }.ToDictionary(
                    language => language,
                    language => shortSurahs.Select(s => s.Meaning[language])),
                iq = _context.Iqra.Select(level => level.Select(page => new object[]
                {
                    page.HowTo["ms"], page.HowTo["en"], page.HowTo["id"],
                    page.Cells.Select(cell => new[] { cell.Arabic, cell.Sound })
                })),
                juz = _context.Juz.Select(juz => juz.Parts.Select(part => new[] { part.Surah, part.From, part.To })),
                surahs = _context.Surahs.Select(s => new[] { s.ArabicName, s.Name })
            };

            return JsonSerializer.Serialize(game, Options);
        }
    }
}
