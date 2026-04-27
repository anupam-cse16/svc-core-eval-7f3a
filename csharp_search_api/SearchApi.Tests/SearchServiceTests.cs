using Microsoft.Extensions.Caching.Memory;
using SearchApi;

namespace SearchApi.Tests;

public class SearchServiceTests
{
    private class FakeDocumentRepository : IDocumentRepository
    {
        private readonly IReadOnlyList<Document> _documents;
        public FakeDocumentRepository(IReadOnlyList<Document> documents) => _documents = documents;
        public IReadOnlyList<Document> GetAllDocuments() => _documents;
    }

    private ISearchService CreateService(IReadOnlyList<Document> docs)
    {
        var repo = new FakeDocumentRepository(docs);
        var cache = new MemoryCache(new MemoryCacheOptions());
        return new SearchService(repo, cache);
    }

    [Fact]
    public void ExactTitleMatch_RanksHighest()
    {
        var docs = new List<Document>
        {
            new("1", "Partial confluent match", "Content", []),
            new("2", "Confluent", "Content", []), // Exact
            new("3", "Other", "confluent", ["confluent"])
        };

        var service = CreateService(docs);
        var results = service.Search("confluent");

        Assert.Equal(3, results.Count);
        Assert.Equal("2", results[0].Id);
        Assert.Equal("1", results[1].Id);
    }

    [Fact]
    public void PhraseMatch_RanksAboveTokenMatch()
    {
        var docs = new List<Document>
        {
            new("1", "Sales presentation and deck", "Content", []),
            new("2", "Awesome Sales Deck", "Content", [])
        };

        var service = CreateService(docs);
        var results = service.Search("sales deck");

        Assert.Equal(2, results.Count);
        Assert.Equal("2", results[0].Id); // Phrase match
        Assert.Equal("1", results[1].Id); // Token match only
    }

    [Fact]
    public void EmptyQuery_ReturnsEmptyResults()
    {
        var service = CreateService(new List<Document>());
        var results = service.Search("   ");
        Assert.Empty(results);
    }

    [Fact]
    public void CaseInsensitiveMatching_WorksCorrectly()
    {
        var docs = new List<Document>
        {
            new("1", "ELASTICSEARCH", "content", [])
        };
        
        var service = CreateService(docs);
        var results = service.Search("ElasticSearch");
        
        Assert.Single(results);
        Assert.Contains("title", results[0].MatchedFields);
    }

    [Fact]
    public void ExcerptGeneration_ReturnsCorrectContext()
    {
        var docs = new List<Document>
        {
            new("1", "Title", "This is a very long text that mentions elasticsearch somewhere in the middle so we can test the excerpt generation.", [])
        };

        var service = CreateService(docs);
        var results = service.Search("elasticsearch");

        Assert.Single(results);
        Assert.Contains("...a very long text that mentions elasticsearch somewhere in the mi...", results[0].Excerpt);
    }
}
