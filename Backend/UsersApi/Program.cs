using Microsoft.EntityFrameworkCore;
using UsersApi.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────

builder.Services.AddControllers();

// SQLite – database file is created next to the binary
var dbPath = Path.Combine(AppContext.BaseDirectory, "users.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Allow the bundled HTML frontend (and any localhost origin during dev)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://localhost:5500",
                "http://127.0.0.1:5500",
                "null"           // file:// origin used when opening index.html directly
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ── App ───────────────────────────────────────────────────────────────────────

var app = builder.Build();

// Auto-create / migrate the SQLite database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();

// Serve the static frontend from wwwroot (index.html)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();
