using INDModule.Core.Search;

namespace INDModule.Core.Tests.Search;

public sealed class SearchQueryTests
{
    [Test]
    [Arguments("двер", "Дверь однопольная", true)]
    [Arguments("ДВЕРЬ", "дверь однопольная", true)]
    [Arguments("польн", "Дверь однопольная", true)]
    [Arguments("  окно ", "Окно 1200", true)]
    [Arguments("окно", "Дверь", false)]
    [Arguments("12", "Д-012", true)]
    [Arguments("abc", null, false)]
    public async Task Matches_IsCaseInsensitivePartialMatch(string query, string? value, bool expected)
    {
        await Assert.That(SearchQuery.Parse(query).Matches(value)).IsEqualTo(expected);
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Parse_BlankText_MatchesEverything(string? text)
    {
        var query = SearchQuery.Parse(text);

        await Assert.That(query.IsEmpty).IsTrue();
        await Assert.That(query.Matches(null)).IsTrue();
    }
}
