namespace INDModule.Core.Templates;

/// <summary>
///     Parses number templates entered by the user.
/// </summary>
public interface INumberTemplateParser
{
    /// <summary>
    ///     Parses the template and reports every problem found in it.
    /// </summary>
    TemplateParseResult Parse(string? text);
}
