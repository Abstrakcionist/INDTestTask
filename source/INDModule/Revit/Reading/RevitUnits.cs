namespace INDModule.Revit.Reading;

/// <summary>
///     Converts Revit internal lengths.
/// </summary>
/// <remarks>
///     Revit stores lengths in decimal feet in every version. A constant is used instead of <c>UnitUtils</c>,
///     whose signature differs between the supported versions.
/// </remarks>
internal static class RevitUnits
{
    private const double MillimetersPerFoot = 304.8;

    public static double FeetToMillimeters(double feet) => feet * MillimetersPerFoot;
}
