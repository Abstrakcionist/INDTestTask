using System.Text;

namespace INDModule.Core.Templates.Segments;

/// <summary>
///     Represents the substitution of the element level name.
/// </summary>
public sealed class LevelNameSegment : ITemplateSegment
{
    /// <inheritdoc />
    public void AppendTo(StringBuilder builder, NumberingContext context)
    {
        builder.Append(context.LevelName);
    }
}
