using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Services;

namespace PebbleQuizGarden.Pages.Setting
{
    public class IndexModel : GamePageModel
    {
        public IndexModel(GameDataService gameDataService)
            : base(gameDataService)
        {
        }

        public override string StartScreen => "settings";
    }
}
