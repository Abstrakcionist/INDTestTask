namespace INDModule.Core.Templates;

/// <summary>
///     Defines the severity of a template diagnostic.
/// </summary>
public enum DiagnosticSeverity
{
    /// <summary>
    ///     The template cannot be used.
    /// </summary>
    Error,

    /// <summary>
    ///     The template can be used, but the result is probably not what the user expects.
    /// </summary>
    Warning
}

/// <summary>
///     Represents a problem found in a number template.
/// </summary>
/// <param name="Severity">The severity of the problem.</param>
/// <param name="Message">The message shown to the user.</param>
public sealed record TemplateDiagnostic(DiagnosticSeverity Severity, string Message);
