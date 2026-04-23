using EMSFactoryDashboard_CSR.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS — allow the WASM frontend to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWasm", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7017",  // WASM project HTTPS port
                "http://localhost:5032"    // WASM project HTTP port
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("AllowWasm");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ── Machines ──────────────────────────────────────────────
app.MapGet("/api/machines", async (AppDbContext db) =>
{
    var machines = await db.EMSFactDashboardMachines
        .OrderBy(m => m.LineNumber)
        .ThenBy(m => m.MachineName)
        .ToListAsync();
    return Results.Ok(machines);
});

// ── Production Logs ───────────────────────────────────────
app.MapGet("/api/production", async (AppDbContext db) =>
{
    var logs = await db.EMSFactDashboardProductionLogs
        .Include(p => p.Machine)
        .OrderByDescending(p => p.ShiftDate)
        .ThenBy(p => p.Machine!.LineNumber)
        .Select(p => new
        {
            p.Id,
            p.MachineId,
            MachineName = p.Machine!.MachineName,
            p.ShiftDate,
            p.ShiftName,
            p.UnitsProduced,
            p.TargetUnits,
            p.DefectCount,
            p.PassCount,
            p.RecordedAt
        })
        .ToListAsync();
    return Results.Ok(logs);
});

app.MapGet("/api/production/today", async (AppDbContext db) =>
{
    var today = new DateTime(2026, 2, 4); // matches seed date
    var logs = await db.EMSFactDashboardProductionLogs
        .Include(p => p.Machine)
        .Where(p => p.ShiftDate.Date == today.Date)
        .Select(p => new
        {
            p.Id,
            p.MachineId,
            MachineName = p.Machine!.MachineName,
            p.ShiftDate,
            p.ShiftName,
            p.UnitsProduced,
            p.TargetUnits,
            p.DefectCount,
            p.PassCount,
            p.RecordedAt
        })
        .ToListAsync();
    return Results.Ok(logs);
});

// ── Inventory ─────────────────────────────────────────────
app.MapGet("/api/inventory", async (AppDbContext db) =>
{
    var items = await db.EMSFactDashboardInventoryItems
        .OrderBy(i => i.StockLevel)
        .ToListAsync();
    return Results.Ok(items);
});

// ── Alerts ────────────────────────────────────────────────
app.MapGet("/api/alerts", async (AppDbContext db) =>
{
    var alerts = await db.EMSFactDashboardAlertLogs
        .OrderByDescending(a => a.TriggeredAt)
        .ToListAsync();
    return Results.Ok(alerts);
});

app.MapGet("/api/alerts/active", async (AppDbContext db) =>
{
    var alerts = await db.EMSFactDashboardAlertLogs
        .Where(a => !a.IsResolved)
        .OrderByDescending(a => a.TriggeredAt)
        .Take(6)
        .ToListAsync();
    return Results.Ok(alerts);
});

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
