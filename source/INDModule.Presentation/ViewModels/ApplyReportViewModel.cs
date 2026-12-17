using INDModule.Core.Model;
using INDModule.Core.Writing;

namespace INDModule.Presentation.ViewModels;

/// <summary>
///     Represents the summary shown after numbers are written to the model.
/// </summary>
public sealed class ApplyReportViewModel
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ApplyReportViewModel" /> class.
    /// </summary>
    /// <param name="report">The result of the operation.</param>
    /// <param name="categoryTitle">The name of the numbered category.</param>
    /// <param name="resolveName">Returns the name of an element by its identifier.</param>
    public ApplyReportViewModel(ApplyReport report, string categoryTitle, Func<long, string> resolveName)
    {
        IsRolledBack = report.IsRolledBack;
        Title = IsRolledBack ? "Номера не записаны" : $"Нумерация: {categoryTitle}";
        Summary = IsRolledBack ? BuildRollbackSummary(report) : BuildSummary(report);
        Skipped = report.Skipped
            .OrderBy(element => element.Reason)
            .ThenBy(element => element.ElementId)
            .Select(element => new SkippedRowViewModel(element.ElementId, resolveName(element.ElementId), DescribeReason(element.Reason), element.Details))
            .ToList();
    }

    /// <summary>
    ///     Gets the title of the summary.
    /// </summary>
    public string Title { get; }

    /// <summary>
    ///     Gets the summary text.
    /// </summary>
    public string Summary { get; }

    /// <summary>
    ///     Gets a value indicating whether Revit rolled the whole operation back.
    /// </summary>
    public bool IsRolledBack { get; }

    /// <summary>
    ///     Gets the skipped elements.
    /// </summary>
    public IReadOnlyList<SkippedRowViewModel> Skipped { get; }

    /// <summary>
    ///     Gets a value indicating whether some elements were skipped.
    /// </summary>
    public bool HasSkipped => Skipped.Count > 0;

    /// <summary>
    ///     Returns the short description of the skip reason.
    /// </summary>
    public static string DescribeReason(SkipReason reason)
    {
        return reason switch
        {
            SkipReason.Conflict => "Конфликт номеров",
            SkipReason.ElementDeleted => "Элемент удалён",
            SkipReason.ParameterMissing => "Нет параметра",
            SkipReason.ParameterReadOnly => "Параметр только для чтения",
            SkipReason.InGroup => "Элемент в группе",
            SkipReason.OwnedByOtherUser => "Занят другим пользователем",
            SkipReason.OutdatedWithCentral => "Устарел относительно хранилища",
            SkipReason.WriteFailed => "Ошибка записи",
            _ => reason.ToString()
        };
    }

    private static string BuildSummary(ApplyReport report)
    {
        var lines = new List<string>
        {
            $"Записано номеров: {report.Updated}",
            $"Уже были актуальны: {report.Unchanged}",
            $"Пропущено: {report.Skipped.Count}"
        };

        if (report.SuppressedWarnings > 0) lines.Add($"Скрыто предупреждений Revit: {report.SuppressedWarnings}");
        lines.Add($"Время записи: {report.Elapsed.TotalSeconds:0.00} с. Отменить операцию можно одним шагом Ctrl+Z в Revit.");

        return string.Join(Environment.NewLine, lines);
    }

    private static string BuildRollbackSummary(ApplyReport report)
    {
        return $"Revit отменил операцию целиком, модель не изменена.{Environment.NewLine}Причина: {report.RollbackReason}";
    }
}

/// <summary>
///     Represents a skipped element in the summary.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="Name">The element name.</param>
/// <param name="Reason">The short reason.</param>
/// <param name="Details">The detailed explanation.</param>
public sealed record SkippedRowViewModel(long ElementId, string Name, string Reason, string Details);
