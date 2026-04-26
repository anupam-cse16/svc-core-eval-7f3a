namespace SearchApi;

public sealed record Document(
    string Id,
    string Title,
    string Content,
    IReadOnlyList<string> Tags
);
