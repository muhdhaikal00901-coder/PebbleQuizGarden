using Microsoft.EntityFrameworkCore;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Models;

namespace PebbleQuizGarden.Services
{
    public class QuestionService
    {
        /// <summary>The game asks ten questions in a round</summary>
        public const int FewestInLevel = 10;

        private readonly AppDbContext _context;
        private readonly DatabaseSetup _database;
        private readonly GameFiles _files;

        public QuestionService(AppDbContext context, DatabaseSetup database, GameFiles files)
        {
            _context = context;
            _database = database;
            _files = files;
        }

        public bool DatabaseReady => _database.IsReady;

        /// <summary>All questions by language, then by topic: from the database, or from the files if there is none</summary>
        public Dictionary<string, Dictionary<string, List<Question>>> GetAll()
        {
            if (!DatabaseReady)
            {
                return _files.Questions;
            }

            return _context.Questions.AsNoTracking().OrderBy(q => q.Id).ToList()
                .GroupBy(q => q.Language)
                .ToDictionary(
                    language => language.Key,
                    language => language.GroupBy(q => q.Topic).ToDictionary(topic => topic.Key, topic => topic.ToList()));
        }

        public async Task<bool> CanDeleteAsync(Question question)
        {
            return await _context.Questions.CountAsync(q =>
                q.Language == question.Language && q.Topic == question.Topic && q.Level == question.Level) > FewestInLevel;
        }

        /// <summary>Returns what is wrong with a question, so that it cannot break the game. Empty when it is fine.</summary>
        public List<string> Check(Question question)
        {
            var problems = new List<string>();
            var answers = new[] { question.Answer, question.Wrong1, question.Wrong2, question.Wrong3 }
                .Select(a => a?.Trim() ?? string.Empty).ToList();

            if (!GameLists.Languages.ContainsKey(question.Language ?? string.Empty))
            {
                problems.Add("Choose a language.");
            }

            if (!GameLists.Topics.ContainsKey(question.Topic ?? string.Empty))
            {
                problems.Add("Choose a topic.");
            }
            else if (question.Topic == "words" && question.Language != "en")
            {
                problems.Add("The topic English words is only for the language English.");
            }

            if (answers.Distinct(StringComparer.OrdinalIgnoreCase).Count() < 4)
            {
                problems.Add("The four answers must be different.");
            }

            var pictureAnswers = answers.Count(a => a.StartsWith(':'));
            if (pictureAnswers is not (0 or 4))
            {
                problems.Add("Use pictures for all four answers, or for none.");
            }

            var names = _files.Pictures.Names;
            var used = answers.Where(a => a.StartsWith(':')).ToList();
            if (question.Picture != "-")
            {
                used.Add(question.Picture ?? string.Empty);
            }

            foreach (var picture in used.Where(p => !p.StartsWith(':') || !names.Contains(p[1..])).Distinct())
            {
                problems.Add($"There is no picture called \"{picture}\". Write : and a name from the list, for example :cat-face, or - for no picture.");
            }

            return problems;
        }
    }
}
