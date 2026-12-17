using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using INDModule.Presentation.ViewModels;

namespace INDModule.Views;

/// <summary>
///     Represents the numbering window.
/// </summary>
public sealed partial class NumberingView
{
    private readonly NumberingViewModel _viewModel;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingView" /> class.
    /// </summary>
    public NumberingView(NumberingViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();

        Loaded += OnLoaded;
        Closing += OnClosing;
        Closed += OnClosed;
        PreviewKeyDown += OnPreviewKeyDown;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        await _viewModel.InitializeAsync();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        _viewModel.SaveSettings();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _viewModel.Dispose();
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.F || Keyboard.Modifiers != ModifierKeys.Control) return;

        SearchBox.Focus();
        SearchBox.SelectAll();
        e.Handled = true;
    }
}
