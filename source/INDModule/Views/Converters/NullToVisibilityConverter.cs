using System.Globalization;
using System.Windows.Data;
using Visibility = System.Windows.Visibility;

namespace INDModule.Views.Converters;

/// <summary>
///     Shows an element when the bound value is not <see langword="null" /> or empty.
/// </summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is null || value is string { Length: 0 } ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
