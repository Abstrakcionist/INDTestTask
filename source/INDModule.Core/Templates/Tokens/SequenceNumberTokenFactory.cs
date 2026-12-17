using INDModule.Core.Templates.Segments;

namespace INDModule.Core.Templates.Tokens;

/// <summary>
///     Creates the sequence number token: <c>{N}</c> or <c>{N:000}</c>, where the number of zeros sets the minimum digits.
/// </summary>
public sealed class SequenceNumberTokenFactory : ITemplateTokenFactory
{
    internal const int MaximumDigits = 10;

    /// <inheritdoc />
    public IReadOnlyList<string> Names { get; } = ["N"];

    /// <inheritdoc />
    public TemplateTokenRole Role => TemplateTokenRole.Sequence;

    /// <inheritdoc />
    public bool TryCreate(string? format, out ITemplateSegment? segment, out string? error)
    {
        segment = null;
        error = null;

        if (format is null)
        {
            segment = new SequenceNumberSegment(1);
            return true;
        }

        if (format.Length == 0 || format.Any(character => character != '0'))
        {
            error = $"Разрядность номера задаётся нулями, например {{N:000}}. Указано: «{format}».";
            return false;
        }

        if (format.Length > MaximumDigits)
        {
            error = $"Разрядность номера не может быть больше {MaximumDigits}.";
            return false;
        }

        segment = new SequenceNumberSegment(format.Length);
        return true;
    }
}
