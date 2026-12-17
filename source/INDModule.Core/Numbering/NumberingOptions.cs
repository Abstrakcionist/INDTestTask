using INDModule.Core.Ordering;

namespace INDModule.Core.Numbering;

/// <summary>
///     Represents the options that define the order of numbering.
/// </summary>
/// <param name="Ordering">The order of elements within a level.</param>
/// <param name="ToleranceMm">The maximum offset, in millimeters, between elements of one row or column.</param>
public sealed record NumberingOptions(OrderingKind Ordering, double ToleranceMm);
