using INDModule.Core.Ordering;

namespace INDModule.Core.Settings;

/// <summary>
///     Represents the numbering settings of one category.
/// </summary>
/// <param name="Template">The number template.</param>
/// <param name="StartNumber">The number of the first element of each level.</param>
/// <param name="Ordering">The order of elements within a level.</param>
/// <param name="ToleranceMm">The maximum offset, in millimeters, between elements of one row or column.</param>
public sealed record CategoryNumberingSettings(string Template, int StartNumber, OrderingKind Ordering, double ToleranceMm)
{
    /// <summary>
    ///     The default start number.
    /// </summary>
    public const int DefaultStartNumber = 1;

    /// <summary>
    ///     The default tolerance: elements whose points differ by less than a meter across the row are read as one row,
    ///     which absorbs different wall thicknesses and room shapes but still separates rooms one above another.
    /// </summary>
    public const double DefaultToleranceMm = 1000;

    /// <summary>
    ///     The largest tolerance accepted from the settings file and the user.
    /// </summary>
    public const double MaximumToleranceMm = 100_000;

    /// <summary>
    ///     Creates the default settings with the specified template.
    /// </summary>
    public static CategoryNumberingSettings CreateDefault(string template)
    {
        return new CategoryNumberingSettings(template, DefaultStartNumber, OrderingKind.RowsTopToBottom, DefaultToleranceMm);
    }
}
