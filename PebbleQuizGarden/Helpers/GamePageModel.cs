using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PebbleQuizGarden.Services;

namespace PebbleQuizGarden.Helpers
{
    /// <summary>
    /// Base class for every page of the game. Each page opens the same game at its own screen,
    /// because music and voices would stop if the browser loaded a new page.
    /// </summary>
    public abstract class GamePageModel : PageModel
    {
        private readonly GameDataService _gameDataService;

        protected GamePageModel(GameDataService gameDataService)
        {
            _gameDataService = gameDataService;
        }

        /// <summary>The name of a screen in wwwroot/js/pages</summary>
        public abstract string StartScreen { get; }

        public void OnGet()
        {
            ViewData["StartScreen"] = StartScreen;
        }

        public IActionResult OnGetGameData()
        {
            return Content(_gameDataService.GetJson(), "application/json; charset=utf-8");
        }
    }
}
