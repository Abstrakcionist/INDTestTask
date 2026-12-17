using INDModule.Core.Elements;

namespace INDModule.Revit.Categories;

/// <summary>
///     Binds a numbered category to the Revit category and parameters.
/// </summary>
/// <param name="Descriptor">The Revit-independent description of the category.</param>
/// <param name="Category">The Revit category of the elements.</param>
/// <param name="NumberParameter">The parameter that receives the number.</param>
/// <param name="NameParameter">
///     The parameter shown as the element name, or <see langword="null" /> to show the family and type name.
/// </param>
public sealed record RevitCategoryDefinition(
    CategoryDescriptor Descriptor,
    BuiltInCategory Category,
    BuiltInParameter NumberParameter,
    BuiltInParameter? NameParameter = null);
