using Nice3point.Revit.Toolkit.External;
using INDApplication.Commands;

namespace INDApplication;

/// <summary>
///     Provides the Revit application entry point.
/// </summary>
[UsedImplicitly]
public class Application : ExternalApplication
{
    /// <inheritdoc />
    public override void OnStartup()
    {
        CreateRibbon();
    }

    private void CreateRibbon()
    {
        var panel = Application.CreatePanel("Commands", "INDApplication");

        panel.AddPushButton<StartupCommand>("Execute")
            .SetImage("/INDApplication;component/Resources/Icons/RibbonIcon16.png")
            .SetLargeImage("/INDApplication;component/Resources/Icons/RibbonIcon32.png");
    }
}
