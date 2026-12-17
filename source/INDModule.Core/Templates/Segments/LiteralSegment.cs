using System.Text;

namespace INDModule.Core.Templates.Segments;

/// <summary>
///     Represents fixed text of a template, such as a prefix or a separator.
/// </summary>
public sealed class LiteralSegment(string text) : ITemplateSegment
{
    /// <summary>
    ///     Gets the fixed text of the segment.
    /// </summary>
    public string Text { get; } = text;

    /// <inheritdoc />
    public void AppendTo(StringBuilder builder, NumberingContext context)
    {
        builder.Append(Text);
    }
}
