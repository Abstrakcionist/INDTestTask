using INDModule.Core.Conflicts;

namespace INDModule.Core.Writing;

/// <summary>
///     Defines how numbers that conflict with other elements are handled on apply.
/// </summary>
public enum ConflictPolicyKind
{
    /// <summary>
    ///     Elements with a conflicting number keep their current value and are listed in the summary.
    /// </summary>
    SkipConflicting,

    /// <summary>
    ///     Conflicting numbers are written; duplicates remain in the model.
    /// </summary>
    WriteAnyway
}

/// <summary>
///     Decides whether a conflicting number is written to the model.
/// </summary>
public interface IConflictPolicy
{
    /// <summary>
    ///     Gets the kind of the policy.
    /// </summary>
    ConflictPolicyKind Kind { get; }

    /// <summary>
    ///     Returns whether the conflicting number is written.
    /// </summary>
    bool AllowsWrite(NumberingConflict conflict);
}

/// <summary>
///     Provides the built-in conflict policies.
/// </summary>
public static class ConflictPolicies
{
    /// <summary>
    ///     Gets the policy that skips conflicting elements.
    /// </summary>
    public static IConflictPolicy SkipConflicting { get; } = new SkipConflictingPolicy();

    /// <summary>
    ///     Gets the policy that writes conflicting numbers.
    /// </summary>
    public static IConflictPolicy WriteAnyway { get; } = new WriteAnywayPolicy();

    /// <summary>
    ///     Gets the policy of the specified kind.
    /// </summary>
    public static IConflictPolicy From(ConflictPolicyKind kind)
    {
        return kind switch
        {
            ConflictPolicyKind.SkipConflicting => SkipConflicting,
            ConflictPolicyKind.WriteAnyway => WriteAnyway,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown conflict policy.")
        };
    }

    private sealed class SkipConflictingPolicy : IConflictPolicy
    {
        public ConflictPolicyKind Kind => ConflictPolicyKind.SkipConflicting;

        public bool AllowsWrite(NumberingConflict conflict) => false;
    }

    private sealed class WriteAnywayPolicy : IConflictPolicy
    {
        public ConflictPolicyKind Kind => ConflictPolicyKind.WriteAnyway;

        public bool AllowsWrite(NumberingConflict conflict) => true;
    }
}
