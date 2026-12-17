using INDModule.Core.Templates;

namespace INDModule.Core.Numbering;

/// <summary>
///     Represents the numbering order of elements, independent of the number template.
/// </summary>
/// <remarks>
///     Ordering depends only on the scope and positions, so the plan is computed once and rendered again
///     on every change of the template or the start number.
/// </remarks>
public sealed class NumberingPlan
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingPlan" /> class.
    /// </summary>
    public NumberingPlan(IReadOnlyList<NumberingSlot> slots)
    {
        Slots = slots;
    }

    /// <summary>
    ///     Gets an empty plan.
    /// </summary>
    public static NumberingPlan Empty { get; } = new([]);

    /// <summary>
    ///     Gets the elements in numbering order, level after level.
    /// </summary>
    public IReadOnlyList<NumberingSlot> Slots { get; }

    /// <summary>
    ///     Renders the numbers of the elements.
    /// </summary>
    /// <param name="template">The number template.</param>
    /// <param name="startNumber">The number of the first element of each level.</param>
    public IReadOnlyList<NumberAssignment> Render(NumberTemplate template, int startNumber)
    {
        var assignments = new NumberAssignment[Slots.Count];
        for (var index = 0; index < Slots.Count; index++)
        {
            var slot = Slots[index];
            var context = new NumberingContext(slot.LevelName, unchecked(startNumber + slot.Ordinal));
            assignments[index] = new NumberAssignment(slot.ElementId, template.Format(context));
        }

        return assignments;
    }
}
