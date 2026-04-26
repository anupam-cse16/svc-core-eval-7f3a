using System.Text.Json;

namespace SearchApi;

public static class DocumentRepository
{
    public static IReadOnlyList<Document> LoadDocuments()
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
