using INDModule.Core.Elements;

namespace INDModule.Core.Ordering;

/// <summary>
///     Orders elements by bands: rows or columns of the plan, each sorted along its direction.
/// </summary>
/// <remarks>
///     <para>
///         Elements are sorted across the bands and swept in that order. A new band starts when an element is
///         farther than the tolerance from the first element of the current band. Comparing with the first
///         element instead of the previous one keeps a slightly sloped line of elements from merging
///         several rows into one.
///     </para>
///     <para>Ties are broken by the element identifier, so the order is deterministic.</para>
/// </remarks>
public sealed class BandSweepOrderingStrategy : ISpatialOrderingStrategy
{
    private readonly Func<PlanPoint, double> _across;
    private readonly Func<PlanPoint, double> _along;

    private BandSweepOrderingStrategy(OrderingKind kind, Func<PlanPoint, double> across, Func<PlanPoint, double> along)
    {
        Kind = kind;
        _across = across;
        _along = along;
    }

    /// <summary>
    ///     Gets the strategy that numbers rows from top to bottom, each row from left to right.
    /// </summary>
    public static BandSweepOrderingStrategy RowsTopToBottom { get; } =
        new(OrderingKind.RowsTopToBottom, point => -point.Y, point => point.X);

    /// <summary>
    ///     Gets the strategy that numbers columns from left to right, each column from top to bottom.
    /// </summary>
    public static BandSweepOrderingStrategy ColumnsLeftToRight { get; } =
        new(OrderingKind.ColumnsLeftToRight, point => point.X, point => -point.Y);

    /// <inheritdoc />
    public OrderingKind Kind { get; }

    /// <inheritdoc />
    public IReadOnlyList<ElementSnapshot> Order(IEnumerable<ElementSnapshot> elements, double toleranceMm)
    {
        var tolerance = Math.Max(0, toleranceMm);
        var sorted = elements
            .Select(element => new Item(element, _across(PositionOf(element)), _along(PositionOf(element))))
            .OrderBy(item => item.Across)
            .ThenBy(item => item.Along)
            .ThenBy(item => item.Element.Id)
            .ToList();

        var result = new List<ElementSnapshot>(sorted.Count);
        var band = new List<Item>();
        var bandStart = 0d;

        foreach (var item in sorted)
        {
            if (band.Count > 0 && item.Across - bandStart > tolerance)
            {
                AppendBand(band, result);
            }

            if (band.Count == 0) bandStart = item.Across;
            band.Add(item);
        }

        AppendBand(band, result);
        return result;
    }

    private static void AppendBand(List<Item> band, List<ElementSnapshot> result)
    {
        result.AddRange(band
            .OrderBy(item => item.Along)
            .ThenBy(item => item.Across)
            .ThenBy(item => item.Element.Id)
            .Select(item => item.Element));

        band.Clear();
    }

    private static PlanPoint PositionOf(ElementSnapshot element)
    {
        return element.Position ?? throw new ArgumentException($"Element {element.Id} has no position.", nameof(element));
    }

    private readonly record struct Item(ElementSnapshot Element, double Across, double Along);
}
