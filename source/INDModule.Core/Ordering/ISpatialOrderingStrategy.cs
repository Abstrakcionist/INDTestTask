using INDModule.Core.Elements;

namespace INDModule.Core.Ordering;

/// <summary>
///     Orders placed elements of one level by their position on the plan.
/// </summary>
public interface ISpatialOrderingStrategy
{
    /// <summary>
    ///     Gets the kind of order the strategy produces.
    /// </summary>
    OrderingKind Kind { get; }

    /// <summary>
    ///     Orders the elements.
    /// </summary>
    /// <param name="elements">The elements to order. Every element must have a position.</param>
    /// <param name="toleranceMm">
    ///     The maximum offset, in millimeters, between elements that still belong to the same row or column.
    /// </param>
    IReadOnlyList<ElementSnapshot> Order(IEnumerable<ElementSnapshot> elements, double toleranceMm);
}
