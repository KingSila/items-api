using ItemsApi.Data;
using ItemsApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("Db")
             ?? throw new InvalidOperationException("Missing ConnectionStrings:Db");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connStr));

var app = builder.Build();

// Basic DB connectivity health
app.MapGet("/health", async (AppDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    return Results.Ok(new { status = "ok", db = canConnect ? "ok" : "down" });
});

app.MapPost("/items", async (AppDbContext db, ItemCreate req) =>
{
    if (string.IsNullOrWhiteSpace(req.Title)) return Results.BadRequest("title required");
    var item = new Item { Title = req.Title.Trim(), Done = false };
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/items/{item.Id}", item);
});

app.MapGet("/items", async (AppDbContext db) =>
    Results.Ok(await db.Items.OrderByDescending(i => i.Id).ToListAsync()));

app.MapGet("/items/{id:int}", async (AppDbContext db, int id) =>
{
    var item = await db.Items.FindAsync(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPatch("/items/{id:int}", async (AppDbContext db, int id, ItemUpdate req) =>
{
    var item = await db.Items.FindAsync(id);
    if (item is null) return Results.NotFound();

    if (req.Title is not null)
    {
        if (string.IsNullOrWhiteSpace(req.Title)) return Results.BadRequest("title cannot be blank");
        item.Title = req.Title.Trim();
    }
    if (req.Done is not null) item.Done = req.Done.Value;

    await db.SaveChangesAsync();
    return Results.Ok(item);
});

app.MapDelete("/items/{id:int}", async (AppDbContext db, int id) =>
{
    var item = await db.Items.FindAsync(id);
    if (item is null) return Results.NotFound();

    db.Remove(item);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

record ItemCreate(string Title);
record ItemUpdate(string? Title, bool? Done);
