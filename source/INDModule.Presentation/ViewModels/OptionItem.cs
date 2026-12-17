namespace INDModule.Presentation.ViewModels;

/// <summary>
///     Represents a choice in a drop-down list.
/// </summary>
/// <param name="Value">The chosen value.</param>
/// <param name="Title">The text shown to the user.</param>
public sealed record OptionItem<T>(T Value, string Title)
{
    /// <inheritdoc />
    public override string ToString() => Title;
}
