using Microsoft.AspNetCore.Mvc;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Services;

namespace PebbleQuizGarden.Pages.Question
{
    public class DeleteModel : AuthenticatedPageModel
    {
        private readonly AppDbContext _context;
        private readonly QuestionService _questionService;
        private readonly GameDataService _gameDataService;

        public DeleteModel(AppDbContext context, QuestionService questionService, GameDataService gameDataService)
        {
            _context = context;
            _questionService = questionService;
            _gameDataService = gameDataService;
        }

        public Models.Question Question { get; set; } = new();

        public bool CanDelete { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            return await LoadAsync(id) ?? Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            var problem = await LoadAsync(id);
            if (problem != null)
            {
                return problem;
            }

            if (!CanDelete)
            {
                return Page();
            }

            _context.Questions.Remove(Question);
            await _context.SaveChangesAsync();
            _gameDataService.Refresh();

            TempData["Message"] = "The question is deleted.";
            return RedirectToPage("./Index", new { Question.Language, Question.Topic });
        }

        /// <summary>Finds the question. Returns where to go instead when that is not possible.</summary>
        private async Task<IActionResult> LoadAsync(int? id)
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
            CanDelete = await _questionService.CanDeleteAsync(question);
            return null;
        }
    }
}
