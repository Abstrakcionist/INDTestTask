using INDModule.Core.Elements;

namespace INDModule.Core.Model;

/// <summary>
///     Represents the elements of a category read from a document.
/// </summary>
/// <param name="Document">The document the elements were read from.</param>
/// <param name="CategoryKey">The key of the category.</param>
/// <param name="Elements">The elements of the category.</param>
public sealed record CategorySnapshot(DocumentInfo Document, string CategoryKey, IReadOnlyList<ElementSnapshot> Elements);
