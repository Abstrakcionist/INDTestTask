namespace INDModule.Core.Search;

/// <summary>
///     Represents the text the user searches for in the table.
/// </summary>
/// <remarks>
///     Matching is case-insensitive and finds the text anywhere inside a value.
///     Ordinal comparison is used: it handles Cyrillic letter case and is fast enough to filter
///     tens of thousands of rows on every keystroke.
/// </remarks>
public sealed class SearchQuery
{
    private readonly string _text;

    private SearchQuery(string text)
    {
        _text = text;
    }

    /// <summary>
    ///     Gets the query that matches every value.
    /// </summary>
    public static SearchQuery Empty { get; } = new(string.Empty);

    /// <summary>
    ///     Gets a value indicating whether the query matches every value.
    /// </summary>
    public bool IsEmpty => _text.Length == 0;

    /// <summary>
    ///     Creates a query from the text entered by the user. Leading and trailing spaces are ignored.
    /// </summary>
    public static SearchQuery Parse(string? text)
    {
        var trimmed = text?.Trim();
        return string.IsNullOrEmpty(trimmed) ? Empty : new SearchQuery(trimmed!);
    }

    /// <summary>
    ///     Returns whether the value contains the query text.
    /// </summary>
    public bool Matches(string? value)
    {
        if (IsEmpty) return true;
        return value is not null && value.IndexOf(_text, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
