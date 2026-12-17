namespace INDModule.Core.Templates;

/// <summary>
///     Represents the result of parsing a number template.
/// </summary>
public sealed class TemplateParseResult
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TemplateParseResult" /> class.
    /// </summary>
    public TemplateParseResult(NumberTemplate? template, IReadOnlyList<TemplateDiagnostic> diagnostics)
    {
        Template = template;
        Diagnostics = diagnostics;
    }

    /// <summary>
    ///     Gets the parsed template, or <see langword="null" /> when the template has errors.
    /// </summary>
    public NumberTemplate? Template { get; }

    /// <summary>
    ///     Gets the errors and warnings found in the template.
    /// </summary>
    public IReadOnlyList<TemplateDiagnostic> Diagnostics { get; }

    /// <summary>
    ///     Gets a value indicating whether the template can be used for numbering.
    /// </summary>
    public bool IsValid => Template is not null;

    /// <summary>
    ///     Gets the errors that prevent using the template.
    /// </summary>
    public IEnumerable<TemplateDiagnostic> Errors => Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

    /// <summary>
    ///     Gets the warnings about the template.
    /// </summary>
    public IEnumerable<TemplateDiagnostic> Warnings => Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Warning);
}
