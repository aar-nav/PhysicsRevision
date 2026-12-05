using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;
using PhysicsRevision.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// SQLite database (App_Data/physics.db by default).
var connectionString = builder.Configuration.GetConnectionString("Physics") ?? "Data Source=App_Data/physics.db";
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
builder.Services.AddDbContext<AppDbContext>(o => o
    .UseSqlite(connectionString)
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

builder.Services.AddRazorPages();

// Performance: compress dynamic responses and cache rendered pages (the content only changes when reseeded).
builder.Services.AddResponseCompression(o =>
{
    o.EnableForHttps = true;
    o.Providers.Add<BrotliCompressionProvider>();
    o.Providers.Add<GzipCompressionProvider>();
    o.MimeTypes = ResponseCompressionDefaults.MimeTypes.Append("image/svg+xml");
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);
builder.Services.AddOutputCache(o =>
{
    o.AddBasePolicy(p => p.Expire(TimeSpan.FromMinutes(30)).SetVaryByQuery("*"));
});

var app = builder.Build();

// When the site is hosted in a sub-folder (e.g. GitHub Pages: /PhysicsRevision), set PathBase so every
// generated link and asset URL includes it. Used by the static export in .github/workflows/pages.yml.
var pathBase = app.Configuration["PathBase"];
if (!string.IsNullOrEmpty(pathBase)) app.UsePathBase(pathBase);

// Apply migrations and seed content on startup.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, app.Logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseRouting();
app.UseOutputCache();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

// Diagrams are stored in SQLite and served from here. The ".svg" suffix lets the static export save them as real files.
app.MapGet("/img/{key}.svg", async (string key, AppDbContext db, HttpContext ctx) =>
{
    var img = await db.Images.Where(i => i.Key == key).Select(i => new { i.ContentType, i.Data }).FirstOrDefaultAsync();
    if (img is null) return Results.NotFound();
    ctx.Response.Headers.CacheControl = "public, max-age=86400";
    return Results.Bytes(img.Data, img.ContentType);
}).CacheOutput(p => p.Expire(TimeSpan.FromDays(1)));

app.Run();
