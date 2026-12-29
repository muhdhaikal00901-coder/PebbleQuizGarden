using PebbleQuizGarden.Data;
using PebbleQuizGarden.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();

// Register the reader for the files in the Data folder
builder.Services.AddSingleton<AppDataContext>();

// Register Game Data Service
builder.Services.AddSingleton<GameDataService>();

var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.Run();
