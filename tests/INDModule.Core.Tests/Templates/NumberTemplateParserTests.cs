using INDModule.Core.Templates;

namespace INDModule.Core.Tests.Templates;

public sealed class NumberTemplateParserTests
{
    private readonly NumberTemplateParser _parser = new();

    [Test]
    [Arguments("Д-{Уровень}-{N:000}", "Этаж 1", 7, "Д-Этаж 1-007")]
    [Arguments("{N}", "L1", 12, "12")]
    [Arguments("{n:00}/{level}", "L2", 3, "03/L2")]
    [Arguments("{ N : 0000 }-{ Уровень }", "L3", 42, "0042-L3")]
    [Arguments("{{{N}}}-{Уровень}", "L1", 5, "{5}-L1")]
    [Arguments("П{N:00}{Уровень}", "", 1, "П01")]
    [Arguments("{N:00}-{Уровень}", "L1", 1234, "1234-L1")]
    public async Task Parse_ValidTemplate_FormatsNumber(string text, string levelName, int number, string expected)
    {
        var result = _parser.Parse(text);

        await Assert.That(result.IsValid).IsTrue();
        await Assert.That(result.Template!.Format(new NumberingContext(levelName, number))).IsEqualTo(expected);
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Parse_EmptyTemplate_ReturnsError(string? text)
    {
        var result = _parser.Parse(text);

        await Assert.That(result.IsValid).IsFalse();
        await Assert.That(result.Errors.Count()).IsEqualTo(1);
    }

    [Test]
    [Arguments("Д-{Уровень", "не закрыта")]
    [Arguments("Д-{Уровень-{N}", "не закрыта")]
    [Arguments("Д-}{N}-{Уровень}", "лишняя закрывающая")]
    [Arguments("Д-{Этаж}-{N}", "неизвестная подстановка {Этаж}")]
    [Arguments("Д-{}-{N}", "пустая подстановка")]
    [Arguments("Д-{N:abc}-{Уровень}", "задаётся нулями")]
    [Arguments("Д-{N:}-{Уровень}", "задаётся нулями")]
    [Arguments("Д-{N:00000000000}-{Уровень}", "не может быть больше")]
    [Arguments("Д-{Уровень:0}-{N}", "не поддерживает формат")]
    [Arguments("Д-{Уровень}", "должен содержать порядковый номер")]
    public async Task Parse_InvalidTemplate_ReportsReadableError(string text, string expectedFragment)
    {
        var result = _parser.Parse(text);

        await Assert.That(result.IsValid).IsFalse();
        await Assert.That(result.Errors.Any(error => error.Message.Contains(expectedFragment))).IsTrue();
    }

    [Test]
    public async Task Parse_ErrorMessage_ContainsOneBasedPosition()
    {
        var result = _parser.Parse("AB}{N}");

        await Assert.That(result.Errors.Single().Message).StartsWith("Символ 3:");
    }

    [Test]
    public async Task Parse_SeveralErrors_ReportsAllOfThem()
    {
        var result = _parser.Parse("{X}-{Y}-{N:z}");

        await Assert.That(result.Errors.Count()).IsEqualTo(3);
    }

    [Test]
    public async Task Parse_TemplateWithoutLevel_IsValidWithWarning()
    {
        var result = _parser.Parse("Д-{N:000}");

        await Assert.That(result.IsValid).IsTrue();
        await Assert.That(result.Warnings.Count()).IsEqualTo(1);
    }

    [Test]
    public async Task Format_NegativeNumber_KeepsSignBeforePadding()
    {
        var template = _parser.Parse("{N:000}-{Уровень}").Template!;

        await Assert.That(template.Format(new NumberingContext("L", -5))).IsEqualTo("-005-L");
    }
}
