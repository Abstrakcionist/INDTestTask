namespace INDModule.Core.Numbering;

/// <summary>
///     Represents the place of an element in the numbering sequence of its level.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="LevelName">The name of the element level, or an empty string when the element has no level.</param>
/// <param name="Ordinal">The zero-based position of the element within its level.</param>
public sealed record NumberingSlot(long ElementId, string LevelName, int Ordinal);
