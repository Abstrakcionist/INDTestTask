using INDApplication.Commands;
using INDModule;
using Nice3point.Revit.Toolkit.External;

namespace INDApplication;

/// <summary>
///     Provides the Revit application entry point.
/// </summary>
[UsedImplicitly]
public class Application : ExternalApplication
{
    private static NumberingModule? _numbering;

    /// <summary>
    ///     Gets the numbering feature of the current Revit session.
    /// </summary>
    /// <remarks>Revit creates commands itself, so they reach the session-wide module through this property.</remarks>
    internal static NumberingModule Numbering =>
        _numbering ?? throw new InvalidOperationException("The numbering module is not started.");

    /// <inheritdoc />
    public override void OnStartup()
    {
        _numbering = new NumberingModule(Application);
        CreateRibbon();
    }

    /// <inheritdoc />
    public override void OnShutdown()
    {
        _numbering?.Dispose();
        _numbering = null;
    }

    private void CreateRibbon()
    {
        var panel = Application.CreatePanel("Нумерация", "IND");

        var button = panel.AddPushButton<ShowNumberingCommand>("Нумерация\nэлементов");
        button.SetImage("/INDApplication;component/Resources/Icons/RibbonIcon16.png");
        button.SetLargeImage("/INDApplication;component/Resources/Icons/RibbonIcon32.png");
        button.SetToolTip("Нумерация стен, дверей, окон и помещений по шаблону");
    }
}
