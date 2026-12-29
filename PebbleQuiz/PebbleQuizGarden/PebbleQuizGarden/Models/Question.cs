namespace PebbleQuizGarden.Models;

public class Question
{
    /// <summary>1 = ages 4 to 5, 2 = ages 6 to 7, 3 = ages 8 to 9</summary>
    public int Level { get; set; }
    public string Text { get; set; } = string.Empty;

    /// <summary>":" and a name from Data/pictures.json, or "-" for no picture</summary>
    public string Picture { get; set; } = "-";

    /// <summary>The right answer. The game mixes it with the wrong ones.</summary>
    public string Answer { get; set; } = string.Empty;
    public List<string> Wrong { get; set; } = new();
    public string Fact { get; set; } = string.Empty;
}
