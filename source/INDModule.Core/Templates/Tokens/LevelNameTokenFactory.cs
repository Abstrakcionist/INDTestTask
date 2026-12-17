using INDModule.Core.Templates.Segments;

namespace INDModule.Core.Templates.Tokens;

/// <summary>
///     Creates the level name token: <c>{Уровень}</c> or <c>{Level}</c>.
/// </summary>
public sealed class LevelNameTokenFactory : ITemplateTokenFactory
{
    /// <inheritdoc />
    public IReadOnlyList<string> Names { get; } = ["Уровень", "Level"];

    /// <inheritdoc />
    public TemplateTokenRole Role => TemplateTokenRole.Level;

    /// <inheritdoc />
    public bool TryCreate(string? format, out ITemplateSegment? segment, out string? error)
    {
        if (format is not null)
        {
            segment = null;
            error = $"Подстановка {{{Names[0]}}} не поддерживает формат.";
            return false;
        }

        segment = new LevelNameSegment();
        error = null;
        return true;
    }
}
