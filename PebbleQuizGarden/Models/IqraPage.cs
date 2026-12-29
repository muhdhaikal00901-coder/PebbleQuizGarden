namespace PebbleQuizGarden.Models;

public class IqraPage
{
    /// <summary>How to read this page, in ms, en and id</summary>
    public Dictionary<string, string> HowTo { get; set; } = new();
    public List<IqraCell> Cells { get; set; } = new();
}

public class IqraCell
{
    public string Arabic { get; set; } = string.Empty;
    public string Sound { get; set; } = string.Empty;
}
