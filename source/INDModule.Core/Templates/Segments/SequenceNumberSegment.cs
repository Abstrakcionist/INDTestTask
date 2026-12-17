using System.Globalization;
using System.Text;

namespace INDModule.Core.Templates.Segments;

/// <summary>
///     Represents the substitution of the sequence number padded with leading zeros.
/// </summary>
public sealed class SequenceNumberSegment : ITemplateSegment
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SequenceNumberSegment" /> class.
    /// </summary>
    /// <param name="minimumDigits">The minimum number of digits; shorter numbers are padded with zeros.</param>
    public SequenceNumberSegment(int minimumDigits)
    {
        if (minimumDigits < 1) throw new ArgumentOutOfRangeException(nameof(minimumDigits));
        MinimumDigits = minimumDigits;
    }

    /// <summary>
    ///     Gets the minimum number of digits of the number.
    /// </summary>
    public int MinimumDigits { get; }

    /// <inheritdoc />
    public void AppendTo(StringBuilder builder, NumberingContext context)
    {
        var number = context.Number;
        if (number < 0) builder.Append('-');

        var digits = Math.Abs((long)number).ToString(CultureInfo.InvariantCulture);
        builder.Append('0', Math.Max(0, MinimumDigits - digits.Length));
        builder.Append(digits);
    }
}
