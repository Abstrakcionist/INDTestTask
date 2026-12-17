namespace INDModule.Core.Elements;

/// <summary>
///     Represents the position of an element projected onto the plan, in millimeters.
/// </summary>
/// <param name="X">The coordinate along the plan X axis (left to right).</param>
/// <param name="Y">The coordinate along the plan Y axis (bottom to top).</param>
public readonly record struct PlanPoint(double X, double Y);
