namespace INDModule.Core.Conflicts;

/// <summary>
///     Provides the comparison used to decide whether two numbers are the same.
/// </summary>
public static class NumberValueComparer
{
    /// <summary>
    ///     Gets the comparer of numbers. Numbers that differ only in letter case are treated as equal,
    ///     because designers read them as the same number on drawings and in schedules.
    /// </summary>
    public static StringComparer Instance { get; } = StringComparer.OrdinalIgnoreCase;
}
