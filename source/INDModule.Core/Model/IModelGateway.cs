namespace INDModule.Core.Model;

/// <summary>
///     Provides access to the active Revit document.
/// </summary>
/// <remarks>
///     Implementations run the work in the Revit API context and complete the tasks on the caller's synchronization
///     context, so the UI stays responsive while Revit is busy.
/// </remarks>
public interface IModelGateway
{
    /// <summary>
    ///     Gets the active document, or <see langword="null" /> when no project is open.
    /// </summary>
    Task<DocumentInfo?> GetActiveDocumentAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Reads the elements of the category from the active document.
    /// </summary>
    /// <exception cref="NumberingException">No document is active or the document cannot be numbered.</exception>
    Task<CategorySnapshot> LoadAsync(string categoryKey, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the identifiers of the elements selected in the document.
    /// </summary>
    /// <exception cref="NumberingException">The document is no longer active.</exception>
    Task<IReadOnlyCollection<long>> GetSelectedElementIdsAsync(Guid documentToken, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Writes the new numbers to the document as one undoable operation.
    /// </summary>
    /// <param name="request">The numbers to write.</param>
    /// <param name="progress">Receives the share of processed elements, from 0 to 1.</param>
    /// <param name="cancellationToken">Cancels the request before it starts in Revit.</param>
    /// <exception cref="NumberingException">The document is no longer active or cannot be modified.</exception>
    Task<ApplyReport> ApplyAsync(ApplyRequest request, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
