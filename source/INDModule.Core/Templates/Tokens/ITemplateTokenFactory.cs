using INDModule.Core.Templates.Segments;

namespace INDModule.Core.Templates.Tokens;

/// <summary>
///     Defines the meaning of a template token for template validation.
/// </summary>
public enum TemplateTokenRole
{
    /// <summary>
    ///     The token renders the sequence number. A template must contain at least one.
    /// </summary>
    Sequence,

    /// <summary>
    ///     The token renders the level name, which keeps numbers unique across levels.
    /// </summary>
    Level,

    /// <summary>
    ///     The token renders any other value.
    /// </summary>
    Other
}

/// <summary>
///     Creates the segment of a template token, such as <c>{N:000}</c>.
/// </summary>
/// <remarks>
///     To add a new token, implement this interface and pass the factory to <see cref="NumberTemplateParser" />.
///     The parser itself does not change.
/// </remarks>
public interface ITemplateTokenFactory
{
    /// <summary>
    ///     Gets the names the token is written with, compared case-insensitively.
    ///     The first name is shown to the user in hints.
    /// </summary>
    IReadOnlyList<string> Names { get; }

    /// <summary>
    ///     Gets the meaning of the token for template validation.
    /// </summary>
    TemplateTokenRole Role { get; }

    /// <summary>
    ///     Creates the segment of the token.
    /// </summary>
    /// <param name="format">The text after the colon, or <see langword="null" /> when the token has no format.</param>
    /// <param name="segment">The created segment.</param>
    /// <param name="error">The message explaining why the format is invalid.</param>
    /// <returns><see langword="true" /> when the segment is created; otherwise, <see langword="false" />.</returns>
    bool TryCreate(string? format, out ITemplateSegment? segment, out string? error);
}
