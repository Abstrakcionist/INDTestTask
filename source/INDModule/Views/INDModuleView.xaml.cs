using INDModule.ViewModels;

namespace INDModule.Views;

/// <summary>
///     Represents the add-in window.
/// </summary>
public sealed partial class INDModuleView
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="INDModuleView" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that the window binds to.</param>
    public INDModuleView(INDModuleViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}
