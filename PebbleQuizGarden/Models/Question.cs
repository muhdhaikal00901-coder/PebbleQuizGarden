using System.ComponentModel.DataAnnotations;

namespace PebbleQuizGarden.Models;

public class Question
{
    public int Id { get; set; }

    /// <summary>Language code, for example ms</summary>
    [Required, StringLength(10)]
    public string Language { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Topic { get; set; } = string.Empty;

    /// <summary>1 = ages 4 to 5, 2 = ages 6 to 7, 3 = ages 8 to 9</summary>
    [Range(1, 3)]
    public int Level { get; set; } = 1;

    [Required, StringLength(200)]
    public string Text { get; set; } = string.Empty;

    /// <summary>":" and a name from Data/pictures.json, or "-" for no picture</summary>
    [Required, StringLength(60)]
    public string Picture { get; set; } = "-";

    /// <summary>The right answer. The game mixes it with the wrong ones.</summary>
    [Required, StringLength(60), Display(Name = "Right answer")]
    public string Answer { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Wrong answer 1")]
    public string Wrong1 { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Wrong answer 2")]
    public string Wrong2 { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Wrong answer 3")]
    public string Wrong3 { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Fact { get; set; } = string.Empty;
}
