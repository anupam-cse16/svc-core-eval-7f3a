namespace SearchApi;

public sealed record SearchResult(
    string Id,
    string Title,
    int Score,
    IReadOnlyList<string> MatchedFields,
    string? Excerpt
);
