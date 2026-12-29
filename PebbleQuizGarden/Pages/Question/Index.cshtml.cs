using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Documents;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Services;
using QuestPDF.Fluent;

namespace PebbleQuizGarden.Pages.Question
{
    public class IndexModel : AuthenticatedPageModel
    {
        private readonly AppDbContext _context;
        private readonly QuestionService _questionService;

        public IndexModel(AppDbContext context, QuestionService questionService)
        {
            _context = context;
            _questionService = questionService;
        }

        [BindProperty(SupportsGet = true)]
        public string Language { get; set; } = "ms";

        [BindProperty(SupportsGet = true)]
        public string Topic { get; set; } = "animals";

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        [TempData]
        public string Message { get; set; }

        public bool DatabaseReady => _questionService.DatabaseReady;

        public PaginatedList<Models.Question> Questions { get; set; }

        public async Task OnGetAsync()
        {
            UseKnownChoice();
            if (DatabaseReady)
            {
                Questions = await PaginatedList<Models.Question>.CreateAsync(Chosen(), PageNumber, 15);
            }
        }

        public async Task<IActionResult> OnGetPdfAsync()
        {
            UseKnownChoice();
            if (!DatabaseReady)
            {
                return RedirectToPage();
            }

            var document = new QuestionSheetDocument(await Chosen().ToListAsync(), Language, Topic);
            return File(document.GeneratePdf(), "application/pdf", $"questions-{Language}-{Topic}.pdf");
        }

        private IQueryable<Models.Question> Chosen()
        {
            return _context.Questions.AsNoTracking()
                .Where(q => q.Language == Language && q.Topic == Topic)
                .OrderBy(q => q.Level).ThenBy(q => q.Id);
        }

        private void UseKnownChoice()
        {
            if (Language == null || !GameLists.Languages.ContainsKey(Language))
            {
                Language = "ms";
            }

            // English words exist only in English
            if (Topic == null || !GameLists.Topics.ContainsKey(Topic) || (Topic == "words" && Language != "en"))
            {
                Topic = "animals";
            }
        }
    }
}
