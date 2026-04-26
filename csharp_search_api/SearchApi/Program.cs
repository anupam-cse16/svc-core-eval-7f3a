using SearchApi;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var documents = DocumentRepository.LoadDocuments();

app.MapGet("/search", (string q, int? limit) =>
{
    var results = SearchService.Search(q, documents, limit ?? 5);
    return Results.Ok(results);
});

app.Run();

public partial class Program { }
