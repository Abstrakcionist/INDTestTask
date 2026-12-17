using System.Diagnostics;
using Autodesk.Revit.UI;
using INDModule.Core.Diagnostics;
using INDModule.Core.Model;
using INDModule.Core.Writing;
using INDModule.Revit.Categories;
using INDModule.Revit.Reading;
using INDModule.Revit.Writing;

namespace INDModule.Revit;

/// <summary>
///     Provides access to the active Revit document through the Revit API dispatcher.
/// </summary>
/// <remarks>
///     Every request is checked against the active document at the moment it runs in Revit. A request prepared for
///     a document that is no longer active is refused, so numbers are never written to another document.
/// </remarks>
public sealed class RevitModelGateway(
    IRevitApiDispatcher dispatcher,
    DocumentRegistry registry,
    RevitCategoryCatalog catalog,
    ElementSnapshotReader reader,
    ElementNumberWriter writer,
    IWritePlanBuilder writePlanBuilder,
    IAppLogger logger) : IModelGateway
{
    private const string TransactionPrefix = "Нумерация элементов: ";

    /// <summary>
    ///     Returns whether the transaction was started by the add-in.
    /// </summary>
    public static bool IsOwnTransaction(string transactionName)
    {
        return transactionName.StartsWith(TransactionPrefix, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public Task<DocumentInfo?> GetActiveDocumentAsync(CancellationToken cancellationToken = default)
    {
        return dispatcher.InvokeAsync(app =>
        {
            var document = app.ActiveUIDocument?.Document;
            return document is null ? null : registry.Describe(document);
        }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<CategorySnapshot> LoadAsync(string categoryKey, CancellationToken cancellationToken = default)
    {
        return dispatcher.InvokeAsync(app =>
        {
            var category = catalog.Get(categoryKey);
            var document = app.ActiveUIDocument?.Document ?? throw new NumberingException("Нет открытого проекта. Откройте проект Revit.");
            if (document.IsFamilyDocument)
            {
                throw new NumberingException("Активный документ — семейство. Перейдите в окно проекта, чтобы нумеровать элементы.");
            }

            var stopwatch = Stopwatch.StartNew();
            var elements = reader.Read(document, category);
            logger.Info($"Read {elements.Count} elements of '{categoryKey}' in the Revit API context in {stopwatch.ElapsedMilliseconds} ms.");

            return new CategorySnapshot(registry.Describe(document), categoryKey, elements);
        }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyCollection<long>> GetSelectedElementIdsAsync(Guid documentToken, CancellationToken cancellationToken = default)
    {
        return dispatcher.InvokeAsync<IReadOnlyCollection<long>>(app =>
        {
            RequireActiveDocument(app, documentToken);
            return app.ActiveUIDocument.Selection.GetElementIds().Select(id => id.ToLongId()).ToList();
        }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApplyReport> ApplyAsync(ApplyRequest request, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        return dispatcher.InvokeAsync(app =>
        {
            var category = catalog.Get(request.CategoryKey);
            var document = RequireActiveDocument(app, request.DocumentToken);
            if (document.IsReadOnly) throw new NumberingException("Документ доступен только для чтения: записать номера нельзя.");

            var currentNumbers = reader.ReadNumbers(document, category);
            var plan = writePlanBuilder.Build(request.Assignments, currentNumbers, ConflictPolicies.From(request.ConflictPolicy));

            return writer.Write(document, category, plan, TransactionPrefix + category.Descriptor.DisplayName, progress);
        }, cancellationToken);
    }

    private Document RequireActiveDocument(UIApplication app, Guid documentToken)
    {
        var document = app.ActiveUIDocument?.Document ?? throw new NumberingException("Нет открытого проекта. Откройте проект Revit.");
        if (registry.Describe(document).Token != documentToken)
        {
            throw new NumberingException(
                "Активный документ изменился. Таблица обновлена для текущего документа — проверьте номера и примените ещё раз.");
        }

        return document;
    }
}
