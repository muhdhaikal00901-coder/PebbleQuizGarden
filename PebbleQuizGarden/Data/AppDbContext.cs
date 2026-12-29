using Microsoft.EntityFrameworkCore;
using PebbleQuizGarden.Models;

namespace PebbleQuizGarden.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Question> Questions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>().HasIndex(q => new { q.Language, q.Topic, q.Level });
    }
}
