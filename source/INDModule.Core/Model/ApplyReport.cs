using INDModule.Core.Writing;

namespace INDModule.Core.Model;

/// <summary>
///     Represents the result of writing numbers to the model.
/// </summary>
public sealed class ApplyReport
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ApplyReport" /> class.
    /// </summary>
    public ApplyReport(int updated, int unchanged, IReadOnlyList<SkippedElement> skipped, int suppressedWarnings,
        TimeSpan elapsed, string? rollbackReason = null)
    {
        Updated = updated;
        Unchanged = unchanged;
        Skipped = skipped;
        SuppressedWarnings = suppressedWarnings;
        Elapsed = elapsed;
        RollbackReason = rollbackReason;
    }

    /// <summary>
    ///     Gets the number of elements that received a new number.
    /// </summary>
    public int Updated { get; }

    /// <summary>
    ///     Gets the number of elements that already had the new number.
    /// </summary>
    public int Unchanged { get; }

    /// <summary>
    ///     Gets the elements that were not numbered and the reasons.
    /// </summary>
    public IReadOnlyList<SkippedElement> Skipped { get; }

    /// <summary>
    ///     Gets the number of Revit warnings suppressed during the operation, such as duplicate marks.
    /// </summary>
    public int SuppressedWarnings { get; }

    /// <summary>
    ///     Gets the duration of the operation in the Revit API context.
    /// </summary>
    public TimeSpan Elapsed { get; }

    /// <summary>
    ///     Gets the reason Revit rolled the whole operation back, or <see langword="null" /> when it was committed.
    /// </summary>
    public string? RollbackReason { get; }

    /// <summary>
    ///     Gets a value indicating whether the operation was rolled back and the model is unchanged.
    /// </summary>
    public bool IsRolledBack => RollbackReason is not null;
}
