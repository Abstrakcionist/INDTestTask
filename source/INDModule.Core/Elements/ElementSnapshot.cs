namespace INDModule.Core.Elements;

/// <summary>
///     Represents an immutable copy of the element data required for numbering.
/// </summary>
/// <remarks>
///     Snapshots are read from the model in the Revit API context and then processed on any thread,
///     so they must not hold references to Revit objects.
/// </remarks>
/// <param name="Id">The element identifier.</param>
/// <param name="Name">The display name of the element.</param>
/// <param name="Level">The level of the element, or <see langword="null" /> when the element has no level.</param>
/// <param name="Position">The plan position of the element, or <see langword="null" /> when the element is not placed.</param>
/// <param name="CurrentValue">The current value of the numbered parameter.</param>
public sealed record ElementSnapshot(long Id, string Name, LevelInfo? Level, PlanPoint? Position, string CurrentValue);
