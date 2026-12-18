using Backend.Models;
using Backend.Services;

const string FrontendCors = "Frontend";

var builder = WebApplication.CreateBuilder(args);

// CORS für das Angular-Frontend (ng serve läuft auf Port 4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCors, policy => policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors(FrontendCors);

app.MapGet("/", () => "Folien-Generator API");

app.MapPost("/api/slides", (SlideRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
        return Results.BadRequest(new { error = "Text darf nicht leer sein." });

    if (request.SlideCount is < 1 or > 20)
        return Results.BadRequest(new { error = "Folienanzahl muss zwischen 1 und 20 liegen." });

    var slides = SlideGenerator.Generate(request.Text, request.SlideCount);
    return Results.Ok(slides);
});

app.Run();
