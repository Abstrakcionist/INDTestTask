namespace INDModule.Core.Model;

/// <summary>
///     Reports changes of the active Revit document and of its content.
/// </summary>
/// <remarks>Events are raised on the Revit thread; subscribers marshal them to their own thread.</remarks>
public interface IActiveDocumentMonitor
{
    /// <summary>
    ///     Occurs when another document becomes active or the active document is closed.
    /// </summary>
    event EventHandler<ActiveDocumentChangedEventArgs>? ActiveDocumentChanged;

    /// <summary>
    ///     Occurs when a document is modified by a transaction that the add-in did not start.
    /// </summary>
    event EventHandler<DocumentModifiedEventArgs>? DocumentModified;
}

/// <summary>
///     Provides data for the <see cref="IActiveDocumentMonitor.ActiveDocumentChanged" /> event.
/// </summary>
public sealed class ActiveDocumentChangedEventArgs(DocumentInfo? document) : EventArgs
{
    /// <summary>
    ///     Gets the new active document, or <see langword="null" /> when no project is open.
    /// </summary>
    public DocumentInfo? Document { get; } = document;
}

/// <summary>
///     Provides data for the <see cref="IActiveDocumentMonitor.DocumentModified" /> event.
/// </summary>
public sealed class DocumentModifiedEventArgs(Guid documentToken) : EventArgs
{
    /// <summary>
    ///     Gets the token of the modified document.
    /// </summary>
    public Guid DocumentToken { get; } = documentToken;
}
