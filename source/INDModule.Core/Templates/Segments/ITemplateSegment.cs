using System.Text;

namespace INDModule.Core.Templates.Segments;

/// <summary>
///     Represents a part of a parsed number template.
/// </summary>
public interface ITemplateSegment
{
    /// <summary>
    ///     Appends the value of the segment for the specified element to the builder.
    /// </summary>
    void AppendTo(StringBuilder builder, NumberingContext context);
}
