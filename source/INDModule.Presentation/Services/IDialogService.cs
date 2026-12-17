using INDModule.Presentation.ViewModels;

namespace INDModule.Presentation.Services;

/// <summary>
///     Shows messages and dialogs to the user.
/// </summary>
public interface IDialogService
{
    /// <summary>
    ///     Shows an error message.
    /// </summary>
    void ShowError(string message);

    /// <summary>
    ///     Asks the user to confirm an action.
    /// </summary>
    /// <returns><see langword="true" /> when the user confirmed the action.</returns>
    bool Confirm(string message);

    /// <summary>
    ///     Shows the summary of written numbers.
    /// </summary>
    void ShowApplyReport(ApplyReportViewModel report);
}
