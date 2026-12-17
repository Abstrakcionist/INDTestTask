using System.Text;
using INDModule.Core.Templates.Segments;

namespace INDModule.Core.Templates;

/// <summary>
///     Represents a validated number template that produces element numbers.
/// </summary>
public sealed class NumberTemplate
{
    private readonly ITemplateSegment[] _segments;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberTemplate" /> class.
    /// </summary>
    /// <param name="source">The template text the segments were parsed from.</param>
    /// <param name="segments">The segments in the order they are rendered.</param>
    public NumberTemplate(string source, IEnumerable<ITemplateSegment> segments)
    {
        Source = source;
        _segments = segments.ToArray();
    }

    /// <summary>
    ///     Gets the template text the template was parsed from.
    /// </summary>
    public string Source { get; }

    /// <summary>
    ///     Gets the segments of the template.
    /// </summary>
    public IReadOnlyList<ITemplateSegment> Segments => _segments;

    /// <summary>
    ///     Renders the number of an element.
    /// </summary>
    public string Format(NumberingContext context)
    {
        var builder = new StringBuilder();
        foreach (var segment in _segments)
        {
            segment.AppendTo(builder, context);
        }

        return builder.ToString();
    }
}
