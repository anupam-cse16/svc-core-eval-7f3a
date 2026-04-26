using SearchApi;

namespace SearchApi.Tests;

public class SearchServiceTests
{
    [Fact]
    public void Search_ReturnsMatchingDocuments()
    {
        var docs = new List<Document>
        {
            new("1", "Confluent Battlecard", "Kafka positioning", ["competitive"]),
            new("2", "Other Doc", "Nothing relevant", [])
        };

        var results = SearchService.Search("confluent", docs);

        Assert.Single(results);
        Assert.Equal("1", results[0].Id);
    }

    [Fact]
    public void TitleMatch_ShouldRankAboveContentMatch()
    {
        var docs = new List<Document>
        {
            new("1", "Generic Battlecard", "Confluent mentioned many times. Confluent Confluent.", []),
            new("2", "Confluent Battlecard", "Short content", [])
        };

        var results = SearchService.Search("confluent", docs);

        Assert.Equal("2", results[0].Id);
    }

    [Fact]
    public void TagMatch_ShouldRankAboveContentMatch()
    {
        var docs = new List<Document>
        {
            new("1", "Generic Overview", "This mentions confluent in content", []),
            new("2", "Partner Overview", "Other content", ["confluent"])
        };

        var results = SearchService.Search("confluent", docs);

        Assert.Equal("2", results[0].Id);
    }
}
