using System.Text;
using INDModule.Core.Templates.Segments;
using INDModule.Core.Templates.Tokens;

namespace INDModule.Core.Templates;

/// <summary>
///     Parses number templates such as <c>Д-{Уровень}-{N:000}</c>.
/// </summary>
/// <remarks>
///     Syntax: text outside braces is copied as is; <c>{Name}</c> or <c>{Name:Format}</c> is a token;
///     <c>{{</c> and <c>}}</c> insert literal braces. Token names are case-insensitive.
/// </remarks>
public sealed class NumberTemplateParser : INumberTemplateParser
{
    private readonly Dictionary<string, ITemplateTokenFactory> _factories = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _availableTokens;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberTemplateParser" /> class with the default tokens.
    /// </summary>
    public NumberTemplateParser() : this([new SequenceNumberTokenFactory(), new LevelNameTokenFactory()])
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberTemplateParser" /> class with the specified tokens.
    /// </summary>
    public NumberTemplateParser(IEnumerable<ITemplateTokenFactory> factories)
    {
        var hints = new List<string>();
        foreach (var factory in factories)
        {
            foreach (var name in factory.Names)
            {
                _factories.Add(name, factory);
            }

            hints.Add($"{{{factory.Names[0]}}}");
        }

        _availableTokens = string.Join(", ", hints);
    }

    /// <inheritdoc />
    public TemplateParseResult Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Failure(new TemplateDiagnostic(DiagnosticSeverity.Error, "Введите шаблон номера, например Д-{Уровень}-{N:000}."));
        }

        var diagnostics = new List<TemplateDiagnostic>();
        var segments = new List<ITemplateSegment>();
        var roles = new HashSet<TemplateTokenRole>();
        var literal = new StringBuilder();

        var index = 0;
        while (index < text!.Length)
        {
            var character = text[index];
            if (character == '{')
            {
                if (IsDoubled(text, index, '{'))
                {
                    literal.Append('{');
                    index += 2;
                    continue;
                }

                index = ParseToken(text, index, literal, segments, roles, diagnostics);
                continue;
            }

            if (character == '}')
            {
                if (IsDoubled(text, index, '}'))
                {
                    literal.Append('}');
                    index += 2;
                    continue;
                }

                diagnostics.Add(Error(index, "лишняя закрывающая скобка «}». Чтобы вставить скобку как текст, удвойте её: }}."));
                index++;
                continue;
            }

            literal.Append(character);
            index++;
        }

        FlushLiteral(literal, segments);
        if (diagnostics.Count == 0)
        {
            AddStructureDiagnostics(roles, diagnostics);
        }

        var hasErrors = diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        var template = hasErrors ? null : new NumberTemplate(text, segments);
        return new TemplateParseResult(template, diagnostics);
    }

    private int ParseToken(string text, int openIndex, StringBuilder literal, List<ITemplateSegment> segments,
        HashSet<TemplateTokenRole> roles, List<TemplateDiagnostic> diagnostics)
    {
        var closeIndex = text.IndexOf('}', openIndex + 1);
        var nestedOpenIndex = text.IndexOf('{', openIndex + 1);
        if (closeIndex < 0 || (nestedOpenIndex >= 0 && nestedOpenIndex < closeIndex))
        {
            diagnostics.Add(Error(openIndex, "не закрыта фигурная скобка «{». Чтобы вставить скобку как текст, удвойте её: {{."));
            return closeIndex < 0 ? text.Length : nestedOpenIndex;
        }

        var body = text.Substring(openIndex + 1, closeIndex - openIndex - 1);
        var separatorIndex = body.IndexOf(':');
        var name = (separatorIndex < 0 ? body : body.Substring(0, separatorIndex)).Trim();
        var format = separatorIndex < 0 ? null : body.Substring(separatorIndex + 1).Trim();

        if (name.Length == 0)
        {
            diagnostics.Add(Error(openIndex, $"пустая подстановка. Доступны: {_availableTokens}."));
        }
        else if (!_factories.TryGetValue(name, out var factory))
        {
            diagnostics.Add(Error(openIndex, $"неизвестная подстановка {{{name}}}. Доступны: {_availableTokens}."));
        }
        else if (!factory.TryCreate(format, out var segment, out var error))
        {
            diagnostics.Add(Error(openIndex, error ?? $"неверный формат подстановки {{{name}}}."));
        }
        else
        {
            FlushLiteral(literal, segments);
            segments.Add(segment!);
            roles.Add(factory.Role);
        }

        return closeIndex + 1;
    }

    private static void AddStructureDiagnostics(HashSet<TemplateTokenRole> roles, List<TemplateDiagnostic> diagnostics)
    {
        if (!roles.Contains(TemplateTokenRole.Sequence))
        {
            diagnostics.Add(new TemplateDiagnostic(DiagnosticSeverity.Error,
                "Шаблон должен содержать порядковый номер {N}, иначе все элементы уровня получат одинаковый номер."));
        }

        if (!roles.Contains(TemplateTokenRole.Level))
        {
            diagnostics.Add(new TemplateDiagnostic(DiagnosticSeverity.Warning,
                "В шаблоне нет {Уровень}: счётчик начинается заново на каждом уровне, поэтому номера на разных уровнях совпадут."));
        }
    }

    private static bool IsDoubled(string text, int index, char character)
    {
        return index + 1 < text.Length && text[index + 1] == character;
    }

    private static void FlushLiteral(StringBuilder literal, List<ITemplateSegment> segments)
    {
        if (literal.Length == 0) return;

        segments.Add(new LiteralSegment(literal.ToString()));
        literal.Clear();
    }

    private static TemplateDiagnostic Error(int index, string message)
    {
        return new TemplateDiagnostic(DiagnosticSeverity.Error, $"Символ {index + 1}: {message}");
    }

    private static TemplateParseResult Failure(TemplateDiagnostic diagnostic)
    {
        return new TemplateParseResult(null, [diagnostic]);
    }
}
