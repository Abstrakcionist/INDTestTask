namespace INDModule.Core.Model;

/// <summary>
///     Describes a Revit document without holding a reference to it.
/// </summary>
/// <param name="Token">
///     The identifier of the open document within the Revit session. Every request to the model carries it,
///     so a request prepared for one document is never executed in another.
/// </param>
/// <param name="Title">The title of the document.</param>
/// <param name="IsReadOnly">Whether the document cannot be modified.</param>
/// <param name="IsFamilyDocument">Whether the document is a family, which has no elements to number.</param>
public sealed record DocumentInfo(Guid Token, string Title, bool IsReadOnly, bool IsFamilyDocument)
{
    /// <summary>
    ///     Gets a value indicating whether elements of the document can be numbered.
    /// </summary>
    public bool CanBeNumbered => !IsReadOnly && !IsFamilyDocument;
}
