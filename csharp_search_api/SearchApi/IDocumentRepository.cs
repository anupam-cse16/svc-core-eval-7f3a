namespace SearchApi;

public interface IDocumentRepository
{
    IReadOnlyList<Document> GetAllDocuments();
}
