using Microsoft.AspNetCore.Mvc;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Services;

namespace PebbleQuizGarden.Pages.Question
{
    public class CreateModel : AuthenticatedPageModel
    {
        private readonly AppDbContext _context;
        private readonly QuestionService _questionService;
        private readonly GameDataService _gameDataService;

        public CreateModel(AppDbContext context, QuestionService questionService, GameDataService gameDataService)
        {
            _context = context;
            _questionService = questionService;
            _gameDataService = gameDataService;
        }

        [BindProperty]
        public Models.Question Question { get; set; } = new();

        public IActionResult OnGet(string language, string topic)
        {
            if (!_questionService.DatabaseReady)
            {
                return RedirectToPage("./Index");
            }

            Question.Language = language ?? "ms";
            Question.Topic = topic ?? "animals";
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!_questionService.DatabaseReady)
            {
                return RedirectToPage("./Index");
            }

            if (ModelState.IsValid)
            {
                _questionService.Check(Question).ForEach(problem => ModelState.AddModelError(string.Empty, problem));
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            Question.Id = 0;
            _context.Questions.Add(Question);
            await _context.SaveChangesAsync();
            _gameDataService.Refresh();

            TempData["Message"] = "The question is saved. It has no recorded voice.";
            return RedirectToPage("./Index", new { Question.Language, Question.Topic });
        }
    }
}
