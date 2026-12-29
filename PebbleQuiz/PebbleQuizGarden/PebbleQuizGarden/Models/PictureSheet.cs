namespace PebbleQuizGarden.Models;

/// <summary>The names of the pictures in wwwroot/images/pictures.webp, 16 in a row, left to right</summary>
public class PictureSheet
{
    public int Rows { get; set; }
    public List<string> Names { get; set; } = new();
}
