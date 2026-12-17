using INDModule.Core.Numbering;

namespace INDModule.Core.Writing;

/// <summary>
///     Decides which numbers are written to the model.
/// </summary>
public interface IWritePlanBuilder
{
    /// <summary>
    ///     Builds the write plan against the current state of the model.
    /// </summary>
    /// <param name="assignments">The new numbers of the elements in the scope.</param>
    /// <param name="currentValues">The current numbers of all elements of the category, read just before writing.</param>
    /// <param name="policy">The policy for conflicting numbers.</param>
    WritePlan Build(IReadOnlyCollection<NumberAssignment> assignments, IReadOnlyDictionary<long, string> currentValues,
        IConflictPolicy policy);
}
