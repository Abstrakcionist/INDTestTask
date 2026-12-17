using Autodesk.Revit.DB.Architecture;
using INDModule.Core.Elements;

namespace INDModule.Revit.Reading;

/// <summary>
///     Finds the plan point that represents an element in the numbering order.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>Doors, windows and rooms: the insertion point, which designers see on the plan.</item>
///         <item>Walls and other curve-based elements: the middle of the location curve.</item>
///         <item>Other elements: the center of the bounding box.</item>
///         <item>Unplaced rooms have no location and no position; they are numbered after placed ones.</item>
///     </list>
/// </remarks>
internal static class PositionResolver
{
    public static PlanPoint? Resolve(Element element)
    {
        if (element is Room { Location: null }) return null;

        var point = element.Location switch
        {
            LocationPoint locationPoint => locationPoint.Point,
            LocationCurve { Curve: { } curve } => curve.Evaluate(0.5, true),
            _ => BoundingBoxCenter(element)
        };

        return point is null
            ? null
            : new PlanPoint(RevitUnits.FeetToMillimeters(point.X), RevitUnits.FeetToMillimeters(point.Y));
    }

    private static XYZ? BoundingBoxCenter(Element element)
    {
        var box = element.get_BoundingBox(null);
        return box is null ? null : (box.Min + box.Max) / 2;
    }
}
