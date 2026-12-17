using INDModule.Core.Numbering;

namespace INDModule.Core.Conflicts;

/// <summary>
///     Finds new numbers that duplicate the numbers of other elements.
/// </summary>
public interface IConflictDetector
{
    /// <summary>
    ///     Finds the conflicts of the new numbers.
    /// </summary>
    /// <param name="assignments">The new numbers of the elements in the scope.</param>
    /// <param name="currentValues">The current numbers of all elements of the category, including the scope.</param>
    /// <returns>The conflicts keyed by the identifier of the element that receives the duplicate number.</returns>
    IReadOnlyDictionary<long, NumberingConflict> Detect(IReadOnlyCollection<NumberAssignment> assignments,
        IEnumerable<ElementValue> currentValues);
}
