using INDModule.Core.Conflicts;
using INDModule.Core.Numbering;

namespace INDModule.Core.Writing;

/// <summary>
///     Decides which numbers are written to the model.
/// </summary>
/// <remarks>
///     Conflicts are detected again against the values read right before writing, because the model may have
///     changed since the table was loaded, for example after synchronization with the central model.
/// </remarks>
public sealed class WritePlanBuilder(IConflictDetector conflictDetector) : IWritePlanBuilder
{
    /// <inheritdoc />
    public WritePlan Build(IReadOnlyCollection<NumberAssignment> assignments, IReadOnlyDictionary<long, string> currentValues,
        IConflictPolicy policy)
    {
        var existing = assignments.Where(assignment => currentValues.ContainsKey(assignment.ElementId)).ToList();
        var conflicts = conflictDetector.Detect(existing,
            currentValues.Select(pair => new ElementValue(pair.Key, pair.Value)));

        var writes = new List<NumberAssignment>();
        var unchanged = new List<long>();
        var skipped = new List<SkippedElement>();

        foreach (var assignment in assignments)
        {
            if (!currentValues.TryGetValue(assignment.ElementId, out var currentValue))
            {
                skipped.Add(new SkippedElement(assignment.ElementId, SkipReason.ElementDeleted, "Элемент удалён из модели."));
            }
            else if (string.Equals(currentValue, assignment.Value, StringComparison.Ordinal))
            {
                unchanged.Add(assignment.ElementId);
            }
            else if (conflicts.TryGetValue(assignment.ElementId, out var conflict) && !policy.AllowsWrite(conflict))
            {
                skipped.Add(new SkippedElement(assignment.ElementId, SkipReason.Conflict, conflict.Description));
            }
            else
            {
                writes.Add(assignment);
            }
        }

        return new WritePlan(writes, unchanged, skipped);
    }
}
