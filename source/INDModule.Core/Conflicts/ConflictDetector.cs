using INDModule.Core.Numbering;

namespace INDModule.Core.Conflicts;

/// <summary>
///     Finds new numbers that duplicate the numbers of other elements of the category.
/// </summary>
/// <remarks>
///     The current numbers of elements in the scope are ignored, because they are about to be replaced.
///     When a number conflicts both outside and inside the scope, the conflict outside the scope is reported,
///     because it is not fixed by renumbering the scope.
/// </remarks>
public sealed class ConflictDetector : IConflictDetector
{
    /// <inheritdoc />
    public IReadOnlyDictionary<long, NumberingConflict> Detect(IReadOnlyCollection<NumberAssignment> assignments,
        IEnumerable<ElementValue> currentValues)
    {
        var scopeIds = new HashSet<long>(assignments.Select(assignment => assignment.ElementId));

        var outOfScopeOwners = currentValues
            .Where(value => !scopeIds.Contains(value.ElementId) && !string.IsNullOrEmpty(value.Value))
            .GroupBy(value => value.Value, NumberValueComparer.Instance)
            .ToDictionary(group => group.Key, group => group.Select(value => value.ElementId).ToList(), NumberValueComparer.Instance);

        var inScopeOwners = assignments
            .Where(assignment => !string.IsNullOrEmpty(assignment.Value))
            .GroupBy(assignment => assignment.Value, NumberValueComparer.Instance)
            .Where(group => group.Skip(1).Any())
            .ToDictionary(group => group.Key, group => group.Select(assignment => assignment.ElementId).ToList(), NumberValueComparer.Instance);

        var conflicts = new Dictionary<long, NumberingConflict>();
        foreach (var assignment in assignments)
        {
            if (string.IsNullOrEmpty(assignment.Value)) continue;

            if (outOfScopeOwners.TryGetValue(assignment.Value, out var outsideIds))
            {
                conflicts[assignment.ElementId] = new NumberingConflict(assignment.ElementId, assignment.Value,
                    ConflictKind.OutOfScopeDuplicate, outsideIds);
            }
            else if (inScopeOwners.TryGetValue(assignment.Value, out var insideIds))
            {
                var others = insideIds.Where(id => id != assignment.ElementId).ToList();
                conflicts[assignment.ElementId] = new NumberingConflict(assignment.ElementId, assignment.Value,
                    ConflictKind.InScopeDuplicate, others);
            }
        }

        return conflicts;
    }
}
