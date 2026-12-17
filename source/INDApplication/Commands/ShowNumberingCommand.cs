using Autodesk.Revit.Attributes;
using Nice3point.Revit.Toolkit.External;

namespace INDApplication.Commands;

/// <summary>
///     Opens the numbering window, or brings it to the front when it is already open.
/// </summary>
[UsedImplicitly]
[Transaction(TransactionMode.Manual)]
public class ShowNumberingCommand : ExternalCommand
{
    /// <inheritdoc />
    public override void Execute()
    {
        // ExternalCommand.Application is UIApplication; the session module lives on INDApplication.Application.
        INDApplication.Application.Numbering.ShowWindow();
    }
}
