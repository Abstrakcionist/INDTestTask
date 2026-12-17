using INDModule.Core.Model;

namespace INDModule.Revit;

/// <summary>
///     Assigns tokens to open documents, so other layers refer to a document without holding it.
/// </summary>
/// <remarks>
///     Revit returns a new wrapper object for the same document on every call, so documents are compared with
///     <see cref="Document.Equals(object)" />. Closed documents become invalid and are dropped on the next lookup.
///     Used only on the Revit thread.
/// </remarks>
public sealed class DocumentRegistry
{
    private readonly List<Entry> _entries = [];

    /// <summary>
    ///     Describes the document, assigning a token on first use.
    /// </summary>
    public DocumentInfo Describe(Document document)
    {
        return new DocumentInfo(GetOrAddToken(document), document.Title, document.IsReadOnly, document.IsFamilyDocument);
    }

    /// <summary>
    ///     Gets the token of a registered document.
    /// </summary>
    /// <returns>The token, or <see langword="null" /> when the document has never been described.</returns>
    public Guid? FindToken(Document document)
    {
        RemoveClosed();
        return _entries.FirstOrDefault(entry => entry.Document.Equals(document))?.Token;
    }

    private Guid GetOrAddToken(Document document)
    {
        var token = FindToken(document);
        if (token is not null) return token.Value;

        var entry = new Entry(document, Guid.NewGuid());
        _entries.Add(entry);
        return entry.Token;
    }

    private void RemoveClosed()
    {
        _entries.RemoveAll(entry => !entry.Document.IsValidObject);
    }

    private sealed record Entry(Document Document, Guid Token);
}
