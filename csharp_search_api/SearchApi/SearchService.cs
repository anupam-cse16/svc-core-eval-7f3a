namespace SearchApi;

public static class SearchService
{
    public static IReadOnlyList<SearchResult> Search(string query, IReadOnlyList<Document> documents, int limit = 5)
    {
        /*
         * TODO: Implement ranking logic.
         *
         * Expected ranking rules:
         * - exact title match should rank highest
         * - partial title match should rank above tag/content matches
         * - tag match should rank above content match
         * - content match should still be returned
         * - include matched fields and short excerpt when content matches
         */
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        var q = query.Trim().ToLowerInvariant();

        return documents
            .Where(d =>
                d.Title.ToLowerInvariant().Contains(q) ||
                d.Content.ToLowerInvariant().Contains(q) ||
                d.Tags.Any(t => t.ToLowerInvariant().Contains(q)))
            .Take(limit)
            .Select(d => new SearchResult(
                d.Id,
                d.Title,
                1,
                new[] { "unknown" },
                null))
            .ToList();
    }
}
