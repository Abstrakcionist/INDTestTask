namespace INDModule.Core.Conflicts;

/// <summary>
///     Defines the kind of a numbering conflict.
/// </summary>
public enum ConflictKind
{
    /// <summary>
    ///     The new number already belongs to an element of the same category outside the scope.
    /// </summary>
    OutOfScopeDuplicate,

    /// <summary>
    ///     Several elements of the scope receive the same new number.
    /// </summary>
    InScopeDuplicate
}

/// <summary>
///     Represents a new number that duplicates the number of another element.
/// </summary>
/// <param name="ElementId">The element that receives the duplicate number.</param>
/// <param name="Value">The duplicate number.</param>
/// <param name="Kind">The kind of the conflict.</param>
/// <param name="ConflictingElementIds">The other elements that have or receive the same number.</param>
public sealed record NumberingConflict(long ElementId, string Value, ConflictKind Kind, IReadOnlyList<long> ConflictingElementIds)
{
    private const int MaximumListedElements = 3;

    /// <summary>
    ///     Gets the description of the conflict shown to the user.
    /// </summary>
    public string Description
    {
        get
        {
            var others = string.Join(", ", ConflictingElementIds.Take(MaximumListedElements));
            if (ConflictingElementIds.Count > MaximumListedElements) others += $" и ещё {ConflictingElementIds.Count - MaximumListedElements}";

            return Kind == ConflictKind.OutOfScopeDuplicate
                ? $"Номер «{Value}» уже есть у элемента вне охвата: {others}"
                : $"Номер «{Value}» получат и другие элементы охвата: {others}";
        }
    }
}
