using Microsoft.EntityFrameworkCore;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Ramanahalli.Data;

var builder = WebApplication.CreateBuilder(args);

// Define database path
var dbPath = Path.Combine(AppContext.BaseDirectory, "rama.db");

// Register DbContext with SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Add controllers and CORS
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p =>
        p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

// Initialize Firebase Admin SDK
var serviceAccountPath = Path.Combine(AppContext.BaseDirectory, "Keys", "ramanahallihelpline-firebase-adminsdk-fbsvc-e5483b5c9b.json");
if (File.Exists(serviceAccountPath))
{
    FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.FromFile(serviceAccountPath)
    });
}

var app = builder.Build();

// Enable middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();        // ✅ Serve HTML/CSS/JS
app.UseCors();
app.UseAuthorization();

app.MapControllers();

// ✅ Fallback to your index.html in wwwroot/assets
app.MapFallbackToFile("index.html");

app.Run();
