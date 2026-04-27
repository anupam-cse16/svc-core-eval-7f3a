using System.Text.Json;

namespace SearchApi;

public class DocumentRepository : IDocumentRepository
{
    private readonly IReadOnlyList<Document> _documents;

    public DocumentRepository()
    {
        _documents = LoadDocuments();
    }

    public IReadOnlyList<Document> GetAllDocuments()
    {
        return _documents;
    }

    private static IReadOnlyList<Document> LoadDocuments()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data", "documents.json");

        if (!File.Exists(path))
        {
            path = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "documents.json");
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Document>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];
    }
}
