using Microsoft.EntityFrameworkCore;

namespace PebbleQuizGarden.Data;

/// <summary>
/// Creates the database when the website starts, and fills it with the questions in Data/Questions the first time.
/// If there is no SQL Server, the game still works with the questions from the files.
/// </summary>
public class DatabaseSetup
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly GameFiles _files;
    private readonly ILogger<DatabaseSetup> _logger;

    public DatabaseSetup(IServiceScopeFactory scopeFactory, GameFiles files, ILogger<DatabaseSetup> logger)
    {
        _scopeFactory = scopeFactory;
        _files = files;
        _logger = logger;
    }

    public bool IsReady { get; private set; }

    public void Run()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.Migrate();

            if (!context.Questions.Any())
            {
                foreach (var (language, topics) in _files.Questions)
                {
                    foreach (var (topic, questions) in topics)
                    {
                        foreach (var question in questions)
                        {
                            question.Language = language;
                            question.Topic = topic;
                            context.Questions.Add(question);
                        }
                    }
                }

                context.SaveChanges();
            }

            IsReady = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "The database did not open. The game uses the questions in Data/Questions, and questions cannot be changed.");
        }
    }
}
