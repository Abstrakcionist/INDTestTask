using INDModule.Core.Elements;

namespace INDModule.Core.Numbering;

/// <summary>
///     Builds the numbering order of elements.
/// </summary>
public interface INumberingPlanner
{
    /// <summary>
    ///     Orders the elements: levels from bottom to top, the counter restarts on each level.
    /// </summary>
    NumberingPlan Plan(IEnumerable<ElementSnapshot> elements, NumberingOptions options);
}
