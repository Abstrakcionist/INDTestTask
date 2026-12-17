namespace INDModule.Core.Elements;

/// <summary>
///     Represents the level that hosts an element.
/// </summary>
/// <param name="Id">The identifier of the level element.</param>
/// <param name="Name">The display name of the level.</param>
/// <param name="Elevation">The elevation of the level, in millimeters. Used to order levels from bottom to top.</param>
public sealed record LevelInfo(long Id, string Name, double Elevation);
