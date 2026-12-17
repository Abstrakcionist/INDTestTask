namespace INDModule.Core.Writing;

/// <summary>
///     Defines why an element was not numbered.
/// </summary>
public enum SkipReason
{
    /// <summary>
    ///     The new number conflicts with another element and the policy skips conflicts.
    /// </summary>
    Conflict,

    /// <summary>
    ///     The element was deleted after the table was loaded.
    /// </summary>
    ElementDeleted,

    /// <summary>
    ///     The element has no numbered parameter.
    /// </summary>
    ParameterMissing,

    /// <summary>
    ///     The numbered parameter is read-only.
    /// </summary>
    ParameterReadOnly,

    /// <summary>
    ///     The element belongs to a group and is changed only by editing the group.
    /// </summary>
    InGroup,

    /// <summary>
    ///     The element is borrowed by another user of the central model.
    /// </summary>
    OwnedByOtherUser,

    /// <summary>
    ///     The element was changed in the central model and the local copy is outdated.
    /// </summary>
    OutdatedWithCentral,

    /// <summary>
    ///     Revit refused to set the value.
    /// </summary>
    WriteFailed
}

/// <summary>
///     Represents an element that was not numbered.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="Reason">The reason the element was skipped.</param>
/// <param name="Details">The explanation shown to the user.</param>
public sealed record SkippedElement(long ElementId, SkipReason Reason, string Details);
