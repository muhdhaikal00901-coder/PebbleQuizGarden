using System.Text.RegularExpressions;
using PebbleQuizGarden.Helpers;
using PebbleQuizGarden.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PebbleQuizGarden.Documents;

/// <summary>A printed list of questions with the right answer underlined, for a teacher to check</summary>
public class QuestionSheetDocument : IDocument
{
    private static readonly string[] Fonts =
    {
        "Gamelatin", "Gamethai", "Gamehindi", "Gametamil", "Gamejawi", "Gamearabic", "Gamechinese", "Segoe UI"
    };

    private readonly List<Question> _questions;
    private readonly string _title;
    private readonly bool _rightToLeft;

    public QuestionSheetDocument(List<Question> questions, string language, string topic)
    {
        _questions = questions;
        _title = $"{GameLists.Languages[language]} - {GameLists.Topics[topic]}";
        _rightToLeft = language is "ar" or "jawi";
    }

    public DocumentMetadata GetMetadata() => new()
    {
        Title = _title,
        Author = "Pebble's Quiz Garden"
    };

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(style => style.FontFamily(Fonts).FontSize(12).FontColor("#3b2240"));

            page.Header().PaddingBottom(12).Text(_title).FontSize(20);
            page.Content().Column(column =>
            {
                foreach (var level in _questions.GroupBy(q => q.Level).OrderBy(g => g.Key))
                {
                    column.Item().PaddingTop(10).PaddingBottom(6).Text(GameLists.Levels[level.Key]).FontSize(15).FontColor("#1c6f3e");
                    foreach (var (question, index) in level.Select((q, i) => (q, i)))
                    {
                        column.Item().ShowEntire().PaddingBottom(9).Element(item => ComposeQuestion(item, question, index + 1));
                    }
                }
            });
            page.Footer().AlignCenter().Text(text =>
            {
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        });
    }

    private void ComposeQuestion(IContainer container, Question question, int number)
    {
        var box = _rightToLeft ? container.ContentFromRightToLeft() : container;
        box.Row(row =>
        {
            row.ConstantItem(28).Text($"{number}.");
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(question.Text);
                column.Item().Text(text =>
                {
                    text.Span(Words(question.Answer)).FontColor("#1c6f3e").Underline();
                    text.Span($"  |  {Words(question.Wrong1)}  |  {Words(question.Wrong2)}  |  {Words(question.Wrong3)}").FontColor("#705a76");
                });
                column.Item().Text(question.Fact).FontSize(10).FontColor("#705a76");
            });
        });
    }

    /// <summary>Shows the picture name :cat-face as "cat face"</summary>
    private static string Words(string answer)
    {
        return answer.StartsWith(':') ? Regex.Replace(answer, "^:([cs]-)?", "").Replace('-', ' ') : answer;
    }
}
