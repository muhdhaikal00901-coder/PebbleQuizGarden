using Microsoft.AspNetCore.Mvc;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Services;

namespace PebbleQuizGarden.Pages.Question
{
    public class EditModel : AuthenticatedPageModel
    {
        private readonly AppDbContext _context;
        private readonly QuestionService _questionService;
        private readonly GameDataService _gameDataService;

        public EditModel(AppDbContext context, QuestionService questionService, GameDataService gameDataService)
        {
            _context = context;
            _questionService = questionService;
            _gameDataService = gameDataService;
        }

        [BindProperty]
        public Models.Question Question { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!_questionService.DatabaseReady)
            {
                return RedirectToPage("./Index");
            }

            var question = await _context.Questions.FindAsync(id ?? 0);
            if (question == null)
            {
                return NotFound();
            }

            Question = question;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!_questionService.DatabaseReady)
            {
                return RedirectToPage("./Index");
            }

            var question = await _context.Questions.FindAsync(Question.Id);
            if (question == null)
            {
                return NotFound();
            }

            // These stay the same, so that every level keeps enough questions for a round
            Question.Language = question.Language;
            Question.Topic = question.Topic;
            Question.Level = question.Level;
            ModelState.Remove("Question.Language");
            ModelState.Remove("Question.Topic");
            ModelState.Remove("Question.Level");

            if (ModelState.IsValid)
            {
                _questionService.Check(Question).ForEach(problem => ModelState.AddModelError(string.Empty, problem));
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Entry(question).CurrentValues.SetValues(Question);
            await _context.SaveChangesAsync();
            _gameDataService.Refresh();

            TempData["Message"] = "The question is saved. A changed sentence has no recorded voice.";
            return RedirectToPage("./Index", new { Question.Language, Question.Topic });
        }
    }
}
