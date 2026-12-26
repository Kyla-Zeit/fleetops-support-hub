using System.Text.Json.Serialization;
using FleetOpsSupportHub.Data;
using Microsoft.EntityFrameworkCore;

// Anchor the content root to the executable folder so appsettings.json is
// found when the packaged app is launched from any working directory.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

// Controllers return entities with navigation properties (for example a
// client's tickets, each pointing back at the client), so ignore reference
// cycles instead of failing serialization with a 500.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Keep the database beside the executable regardless of the working
// directory the app was launched from.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString) ||
    connectionString.Equals("Data Source=fleetops.db", StringComparison.OrdinalIgnoreCase))
{
    connectionString = $"Data Source={Path.Combine(AppContext.BaseDirectory, "fleetops.db")}";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    app = "FleetOps Support Hub",
    utc = DateTime.UtcNow
}));

app.Run();
