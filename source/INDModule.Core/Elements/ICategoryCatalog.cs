namespace INDModule.Core.Elements;

/// <summary>
///     Provides the categories available for numbering.
/// </summary>
public interface ICategoryCatalog
{
    /// <summary>
    ///     Gets the categories in the order they are shown to the user.
    /// </summary>
    IReadOnlyList<CategoryDescriptor> Categories { get; }
}
