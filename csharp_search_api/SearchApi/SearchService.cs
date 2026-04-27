using Microsoft.Extensions.Caching.Memory;

namespace SearchApi;

public class SearchService : ISearchService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IMemoryCache _cache;

    public SearchService(IDocumentRepository documentRepository, IMemoryCache cache)
    {
        _documentRepository = documentRepository;
        _cache = cache;
    }

    public IReadOnlyList<SearchResult> Search(string query, int limit = 5)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        var normalizedQuery = query.Trim().ToLowerInvariant();
        var cacheKey = $"search_{normalizedQuery}_{limit}";

        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<SearchResult>? cachedResults))
        {
            return cachedResults ?? [];
        }

        var documents = _documentRepository.GetAllDocuments();
        var results = CalculateRankings(normalizedQuery, documents)
            .OrderByDescending(r => r.Score)
            .Take(limit)
            .ToList();

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));

        _cache.Set(cacheKey, results, cacheOptions);

        return results;
    }

    private IEnumerable<SearchResult> CalculateRankings(string query, IReadOnlyList<Document> documents)
    {
        var tokens = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var doc in documents)
        {
            var score = 0;
            var matchedFields = new HashSet<string>();
            string? excerpt = null;

            var titleLower = doc.Title.ToLowerInvariant();
            var contentLower = doc.Content.ToLowerInvariant();
            
            // Phrase match bonuses
            if (titleLower == query)
            {
                score += 100;
                matchedFields.Add("title");
            }
            else if (titleLower.Contains(query))
            {
                score += 75;
                matchedFields.Add("title");
            }

            if (doc.Tags.Any(t => t.ToLowerInvariant() == query || t.ToLowerInvariant().Contains(query)))
            {
                score += 50;
                matchedFields.Add("tags");
            }

            if (contentLower.Contains(query))
            {
                score += 25;
                matchedFields.Add("content");
                excerpt ??= GenerateExcerpt(doc.Content, query);
            }

            // Token match base points
            foreach (var token in tokens)
            {
                if (titleLower.Contains(token))
                {
                    score += 20;
                    matchedFields.Add("title");
                }
                
                if (doc.Tags.Any(t => t.ToLowerInvariant().Contains(token)))
                {
                    score += 10;
                    matchedFields.Add("tags");
                }
                
                if (contentLower.Contains(token))
                {
                    score += 5;
                    matchedFields.Add("content");
                    excerpt ??= GenerateExcerpt(doc.Content, token);
                }
            }

            if (score > 0)
            {
                yield return new SearchResult(
                    doc.Id,
                    doc.Title,
                    score,
                    matchedFields.ToList(),
                    excerpt
                );
            }
        }
    }

    private string GenerateExcerpt(string content, string term)
    {
        var index = content.ToLowerInvariant().IndexOf(term, StringComparison.Ordinal);
        if (index < 0) return string.Empty;

        var start = Math.Max(0, index - 30);
        var length = Math.Min(content.Length - start, term.Length + 60);
        
        var excerpt = content.Substring(start, length).Trim();
        
        if (start > 0) excerpt = "..." + excerpt;
        if (start + length < content.Length) excerpt += "...";

        return excerpt;
    }
}
