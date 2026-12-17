using INDModule.Core.Numbering;

namespace INDModule.Core.Writing;

/// <summary>
///     Represents the decision of which numbers are written to the model.
/// </summary>
public sealed class WritePlan
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="WritePlan" /> class.
    /// </summary>
    public WritePlan(IReadOnlyList<NumberAssignment> writes, IReadOnlyList<long> unchanged, IReadOnlyList<SkippedElement> skipped)
    {
        Writes = writes;
        Unchanged = unchanged;
        Skipped = skipped;
    }

    /// <summary>
    ///     Gets the numbers to write.
    /// </summary>
    public IReadOnlyList<NumberAssignment> Writes { get; }

    /// <summary>
    ///     Gets the elements that already have the new number. They are not touched, so they are not borrowed
    ///     from the central model.
    /// </summary>
    public IReadOnlyList<long> Unchanged { get; }

    /// <summary>
    ///     Gets the elements that are not numbered and the reasons.
    /// </summary>
    public IReadOnlyList<SkippedElement> Skipped { get; }
}
