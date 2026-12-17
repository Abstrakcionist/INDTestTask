namespace INDModule.Core.Conflicts;

/// <summary>
///     Represents the current value of the numbered parameter of an element.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="Value">The current value of the parameter.</param>
public readonly record struct ElementValue(long ElementId, string Value);
