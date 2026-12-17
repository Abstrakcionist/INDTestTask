using System.Windows;
using INDModule.Presentation.Services;
using INDModule.Presentation.ViewModels;

namespace INDModule.Views.Services;

/// <summary>
///     Shows dialogs owned by the numbering window.
/// </summary>
/// <remarks>Dialogs are modal to the numbering window only, so Revit stays available while a dialog is open.</remarks>
public sealed class WpfDialogService : IDialogService
{
    private const string Caption = "Нумерация элементов";

    /// <summary>
    ///     Gets or sets the window that owns the dialogs.
    /// </summary>
    public Window? Owner { get; set; }

    /// <inheritdoc />
    public void ShowError(string message)
    {
        if (Owner is null)
        {
            MessageBox.Show(message, Caption, MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        MessageBox.Show(Owner, message, Caption, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <inheritdoc />
    public bool Confirm(string message)
    {
        var result = Owner is null
            ? MessageBox.Show(message, Caption, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
            : MessageBox.Show(Owner, message, Caption, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

        return result == MessageBoxResult.Yes;
    }

    /// <inheritdoc />
    public void ShowApplyReport(ApplyReportViewModel report)
    {
        var view = new ApplyReportView(report) { Owner = Owner };
        view.ShowDialog();
    }
}
