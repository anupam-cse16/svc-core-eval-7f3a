namespace SearchApi;

public interface ISearchService
{
    IReadOnlyList<SearchResult> Search(string query, int limit = 5);
}
