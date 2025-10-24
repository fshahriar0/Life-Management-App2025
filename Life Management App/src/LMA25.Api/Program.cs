using LMA25.Application;
using LMA25.Domain;
using LMA25.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=lma25.db"));
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddHttpClient();
builder.Services.AddScoped<IAiService, DevAiService>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
var app = builder.Build();
app.UseCors();
app.UseSwagger(); app.UseSwaggerUI();
using(var scope=app.Services.CreateScope()){ var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.Database.EnsureCreated(); }
app.MapGet("/", () => Results.Redirect("/swagger"));

// Notes
app.MapGet("/api/notes", async (IRepository<Note> repo) => await repo.ListAsync());
app.MapPost("/api/notes", async ([FromBody] Note n, IRepository<Note> repo) => Results.Created($"/api/notes/{n.Id}", await repo.AddAsync(n)));
app.MapPost("/api/notes/{id:guid}/analyze", async (Guid id, IRepository<Note> repo, IAiService ai) => {
    var n = await repo.GetAsync(id); if (n is null) return Results.NotFound();
    var a = await ai.AnalyzeNoteAsync(n.Content); foreach (var t in a.SuggestedTags) if (!n.Tags.Contains(t)) n.Tags.Add(t);
    await repo.UpdateAsync(n.Id, n); return Results.Ok(a);
});

// Weather
app.MapPost("/api/weather", async ([FromBody] GeoInput input, IConfiguration cfg, IHttpClientFactory http, IRepository<WeatherSnapshot> repo) => {
    string? key = cfg["OpenWeather:ApiKey"];
    if(!string.IsNullOrWhiteSpace(key)){
        try{
            var client=http.CreateClient();
            var url=$"https://api.openweathermap.org/data/2.5/weather?lat={input.Lat}&lon={input.Lon}&appid={key}&units=metric";
            var json = await client.GetFromJsonAsync<OpenWeatherResponse>(url);
            var snap = new WeatherSnapshot{ Latitude=input.Lat, Longitude=input.Lon, Summary=json?.Weather?.FirstOrDefault()?.Main ?? "Clear", TempC=json?.Main?.Temp ?? 20 };
            await repo.AddAsync(snap); return Results.Ok(snap);
        } catch { /* fall through */ }
    }
    var stub=new WeatherSnapshot{ Latitude=input.Lat, Longitude=input.Lon, Summary="Sunny (stub)", TempC=21.5 };
    await repo.AddAsync(stub); return Results.Ok(stub);
});

// Photos
app.MapPost("/api/photos/upload", async (HttpRequest req, IRepository<PhotoInfo> repo, IWebHostEnvironment env) => {
    if(!req.HasFormContentType) return Results.BadRequest("multipart/form-data expected");
    var form = await req.ReadFormAsync();
    var file = form.Files.FirstOrDefault(); if (file is null) return Results.BadRequest("No file");
    var uploads=Path.Combine(env.ContentRootPath, "uploads"); Directory.CreateDirectory(uploads);
    var path=Path.Combine(uploads, file.FileName); using(var fs=File.Create(path)){ await file.CopyToAsync(fs); }
    var (camera, taken) = PhotoHelper.ExtractExif(path);
    var info = new PhotoInfo{ FileName=file.FileName, SizeBytes=file.Length, CameraModel=camera };
    await repo.AddAsync(info);
    return Results.Ok(new { info.Id, info.HashId, info.FileName, info.SizeBytes, CameraModel=camera, Taken=taken });
});

app.Run();

record GeoInput(double Lat, double Lon);
class OpenWeatherResponse { public WeatherInfo[] Weather { get; set; } = Array.Empty<WeatherInfo>(); public MainInfo Main { get; set; } = new(); }
class WeatherInfo { public string Main { get; set; } = ""; public string Description { get; set; } = ""; }
class MainInfo { public double Temp { get; set; } }
