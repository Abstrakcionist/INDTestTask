namespace INDModule.Core.Numbering;

/// <summary>
///     Represents the new number of an element.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="Value">The new value of the numbered parameter.</param>
public sealed record NumberAssignment(long ElementId, string Value);
