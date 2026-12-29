using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PebbleQuizGarden.Data;
using PebbleQuizGarden.Services;
using QuestPDF.Drawing;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages(options =>
{
    // Only a signed-in admin can manage questions
    options.Conventions.AuthorizeFolder("/Question");
});
builder.Services.AddMemoryCache();

// Register Question and Game Data Services
builder.Services.AddSingleton<GameFiles>();
builder.Services.AddSingleton<DatabaseSetup>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<GameDataService>();

// Add EF Core DbContexts
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Authentication & Cookie Setup
builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Error";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Slow down password guessing: 20 visits to the login page each minute from one address
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("Login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));
});

// The Community licence is free for small companies. Read questpdf.com/license before you sell.
QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;
foreach (var font in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Documents", "Fonts"), "*.ttf"))
{
    using var stream = File.OpenRead(font);
    FontManager.RegisterFontWithCustomName("Game" + Path.GetFileNameWithoutExtension(font), stream);
}

var app = builder.Build();

// Create the database and add the first questions
app.Services.GetRequiredService<DatabaseSetup>().Run();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();
