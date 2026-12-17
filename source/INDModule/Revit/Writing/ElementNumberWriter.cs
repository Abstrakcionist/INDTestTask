using System.Diagnostics;
using INDModule.Core.Diagnostics;
using INDModule.Core.Model;
using INDModule.Core.Writing;
using INDModule.Revit.Categories;

namespace INDModule.Revit.Writing;

/// <summary>
///     Writes numbers to the model as one transaction.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>One transaction gives one step in the Revit undo list.</item>
///         <item>
///             Elements that cannot be changed are checked before the transaction and skipped with a reason, so they never
///             roll back the whole operation.
///         </item>
///         <item>
///             In a workshared model all elements are borrowed with one request to the central model before writing,
///             instead of an implicit request per element.
///         </item>
///     </list>
///     Must be called in the Revit API context.
/// </remarks>
public sealed class ElementNumberWriter(IAppLogger logger)
{
    private const int ProgressStep = 250;

    /// <summary>
    ///     Writes the planned numbers.
    /// </summary>
    /// <exception cref="NumberingException">The central model cannot be reached to borrow elements.</exception>
    public ApplyReport Write(Document document, RevitCategoryDefinition category, WritePlan plan, string transactionName,
        IProgress<double>? progress)
    {
        var stopwatch = Stopwatch.StartNew();
        var skipped = new List<SkippedElement>(plan.Skipped);

        var targets = Prepare(document, category, plan, skipped);
        if (document.IsWorkshared) targets = Borrow(document, targets, skipped);

        var suppressor = new WarningSuppressor();
        var updated = 0;

        using (var transaction = new Transaction(document, transactionName))
        {
            var options = transaction.GetFailureHandlingOptions();
            options.SetFailuresPreprocessor(suppressor);
            options.SetClearAfterRollback(true);
            transaction.SetFailureHandlingOptions(options);
            transaction.Start();

            for (var index = 0; index < targets.Count; index++)
            {
                var target = targets[index];
                if (TrySet(target, out var error))
                {
                    updated++;
                }
                else
                {
                    skipped.Add(new SkippedElement(target.ElementId, SkipReason.WriteFailed, error));
                }

                if (index % ProgressStep == 0) progress?.Report((double)index / targets.Count);
            }

            var status = transaction.Commit();
            progress?.Report(1);

            if (status != TransactionStatus.Committed)
            {
                var reason = suppressor.ErrorSummary ?? $"транзакция завершилась со статусом {status}";
                logger.Warning($"Numbering transaction was rolled back: {reason}");
                return new ApplyReport(0, plan.Unchanged.Count, skipped, suppressor.SuppressedWarnings, stopwatch.Elapsed, reason);
            }
        }

        return new ApplyReport(updated, plan.Unchanged.Count, skipped, suppressor.SuppressedWarnings, stopwatch.Elapsed);
    }

    private static List<Target> Prepare(Document document, RevitCategoryDefinition category, WritePlan plan, List<SkippedElement> skipped)
    {
        var targets = new List<Target>(plan.Writes.Count);
        foreach (var write in plan.Writes)
        {
            var element = document.GetElement(write.ElementId.ToRevitElementId());
            if (element is null)
            {
                skipped.Add(new SkippedElement(write.ElementId, SkipReason.ElementDeleted, "Элемент удалён из модели."));
                continue;
            }

            if (element.GroupId != ElementId.InvalidElementId)
            {
                var groupName = document.GetElement(element.GroupId)?.Name;
                skipped.Add(new SkippedElement(write.ElementId, SkipReason.InGroup,
                    $"Элемент входит в группу «{groupName}». Номер меняется в режиме редактирования группы."));
                continue;
            }

            var parameter = element.get_Parameter(category.NumberParameter);
            if (parameter is null)
            {
                skipped.Add(new SkippedElement(write.ElementId, SkipReason.ParameterMissing,
                    $"У элемента нет параметра «{category.Descriptor.ParameterName}»."));
                continue;
            }

            if (parameter.IsReadOnly)
            {
                skipped.Add(new SkippedElement(write.ElementId, SkipReason.ParameterReadOnly,
                    $"Параметр «{category.Descriptor.ParameterName}» доступен только для чтения."));
                continue;
            }

            targets.Add(new Target(write.ElementId, element.Id, parameter, write.Value));
        }

        return targets;
    }

    private List<Target> Borrow(Document document, List<Target> targets, List<SkippedElement> skipped)
    {
        var available = new List<Target>(targets.Count);
        var toBorrow = new List<ElementId>();

        foreach (var target in targets)
        {
            var updates = WorksharingUtils.GetModelUpdatesStatus(document, target.RevitId);
            if (updates is ModelUpdatesStatus.UpdatedInCentral or ModelUpdatesStatus.DeletedInCentral)
            {
                skipped.Add(new SkippedElement(target.ElementId, SkipReason.OutdatedWithCentral,
                    "Элемент изменён в хранилище другим пользователем. Выполните «Обновить до последней версии» и повторите."));
                continue;
            }

            var checkout = WorksharingUtils.GetCheckoutStatus(document, target.RevitId, out var owner);
            if (checkout == CheckoutStatus.OwnedByOtherUser)
            {
                skipped.Add(new SkippedElement(target.ElementId, SkipReason.OwnedByOtherUser, $"Элемент занят пользователем {owner}."));
                continue;
            }

            if (checkout == CheckoutStatus.NotOwned) toBorrow.Add(target.RevitId);
            available.Add(target);
        }

        if (toBorrow.Count == 0) return available;

        ICollection<ElementId> borrowed;
        try
        {
            borrowed = WorksharingUtils.CheckoutElements(document, toBorrow);
        }
        catch (Exception exception)
        {
            logger.Error("Cannot borrow elements from the central model.", exception);
            throw new NumberingException($"Не удалось занять элементы в хранилище: {exception.Message}", exception);
        }

        var borrowedIds = new HashSet<long>(borrowed.Select(id => id.ToLongId()));
        var notOwnedIds = new HashSet<long>(toBorrow.Select(id => id.ToLongId()));
        var result = new List<Target>(available.Count);

        foreach (var target in available)
        {
            if (notOwnedIds.Contains(target.ElementId) && !borrowedIds.Contains(target.ElementId))
            {
                skipped.Add(new SkippedElement(target.ElementId, SkipReason.OwnedByOtherUser,
                    "Элемент не удалось занять: вероятно, его только что занял другой пользователь."));
                continue;
            }

            result.Add(target);
        }

        return result;
    }

    private bool TrySet(Target target, out string error)
    {
        try
        {
            if (target.Parameter.Set(target.Value))
            {
                error = string.Empty;
                return true;
            }

            error = "Revit не принял значение параметра.";
            return false;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            logger.Warning($"Cannot set the number of element {target.ElementId}.", exception);
            error = exception.Message;
            return false;
        }
    }

    private sealed record Target(long ElementId, ElementId RevitId, Parameter Parameter, string Value);
}
