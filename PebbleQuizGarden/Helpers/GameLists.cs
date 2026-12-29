namespace PebbleQuizGarden.Helpers
{
    /// <summary>The languages, topics and levels that the game knows</summary>
    public static class GameLists
    {
        public static readonly Dictionary<string, string> Languages = new()
        {
            ["ms"] = "Bahasa Melayu", ["en"] = "English", ["id"] = "Bahasa Indonesia", ["jawi"] = "Jawi", ["ar"] = "Arabic",
            ["zh"] = "Chinese", ["ta"] = "Tamil", ["hi"] = "Hindi", ["th"] = "Thai"
        };

        /// <summary>Counting and sums are not here, because the game makes those questions itself</summary>
        public static readonly Dictionary<string, string> Topics = new()
        {
            ["animals"] = "Animals", ["shapes"] = "Colours and shapes", ["space"] = "Space", ["body"] = "Body",
            ["food"] = "Food", ["words"] = "English words"
        };

        public static readonly Dictionary<int, string> Levels = new()
        {
            [1] = "Level 1 (ages 4-5)", [2] = "Level 2 (ages 6-7)", [3] = "Level 3 (ages 8-9)"
        };
    }
}
