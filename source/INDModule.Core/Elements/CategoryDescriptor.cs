namespace INDModule.Core.Elements;

/// <summary>
///     Describes a category whose elements can be numbered.
/// </summary>
/// <param name="Key">The stable identifier of the category. Used as the key of the saved settings.</param>
/// <param name="DisplayName">The category name shown to the user.</param>
/// <param name="ParameterName">The name of the parameter that receives the number.</param>
/// <param name="DefaultTemplate">The number template used until the user saves their own.</param>
public sealed record CategoryDescriptor(string Key, string DisplayName, string ParameterName, string DefaultTemplate);
