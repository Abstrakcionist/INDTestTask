using INDModule.Core.Elements;
using INDModule.Core.Ordering;

namespace INDModule.Core.Numbering;

/// <summary>
///     Builds the numbering order of elements level by level.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>Levels are ordered by elevation from bottom to top; elements without a level form the last group.</item>
///         <item>Placed elements of a group are ordered by the spatial strategy.</item>
///         <item>
///             Elements without a position, such as unplaced rooms, follow the placed elements of their group
///             in the order of identifiers, so they never shift the numbers of placed elements.
///         </item>
///     </list>
/// </remarks>
public sealed class NumberingPlanner(IOrderingStrategyProvider strategies) : INumberingPlanner
{
    /// <inheritdoc />
    public NumberingPlan Plan(IEnumerable<ElementSnapshot> elements, NumberingOptions options)
    {
        var strategy = strategies.Get(options.Ordering);
        var slots = new List<NumberingSlot>();

        var groups = elements
            .GroupBy(element => element.Level?.Id)
            .Select(group => new { Level = group.First().Level, Elements = group.ToList() })
            .OrderBy(group => group.Level is null)
            .ThenBy(group => group.Level?.Elevation ?? 0)
            .ThenBy(group => group.Level?.Name, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(group => group.Level?.Id ?? 0);

        foreach (var group in groups)
        {
            var levelName = group.Level?.Name ?? string.Empty;
            var placed = strategy.Order(group.Elements.Where(element => element.Position is not null), options.ToleranceMm);
            var unplaced = group.Elements.Where(element => element.Position is null).OrderBy(element => element.Id);

            var ordinal = 0;
            foreach (var element in placed.Concat(unplaced))
            {
                slots.Add(new NumberingSlot(element.Id, levelName, ordinal++));
            }
        }

        return new NumberingPlan(slots);
    }
}
