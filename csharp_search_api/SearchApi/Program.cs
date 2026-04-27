using Microsoft.AspNetCore.Diagnostics;
using SearchApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddMemoryCache();

// Exception handler registration
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.MapGet("/search", (string q, int? limit, ISearchService searchService) =>
{
    var results = searchService.Search(q, limit ?? 5);
    return Results.Ok(results);
});

app.Run();

public partial class Program { }
