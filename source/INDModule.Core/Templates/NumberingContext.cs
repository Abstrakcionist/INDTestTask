namespace INDModule.Core.Templates;

/// <summary>
///     Represents the values substituted into a number template for a single element.
/// </summary>
/// <param name="LevelName">The name of the element level, or an empty string when the element has no level.</param>
/// <param name="Number">The sequence number of the element within its level.</param>
public readonly record struct NumberingContext(string LevelName, int Number);
