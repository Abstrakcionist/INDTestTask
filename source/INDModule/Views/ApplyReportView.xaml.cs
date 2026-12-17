using System.Text;
using System.Windows;
using INDModule.Presentation.ViewModels;

namespace INDModule.Views;

/// <summary>
///     Represents the summary window shown after numbers are written.
/// </summary>
public sealed partial class ApplyReportView
{
    private readonly ApplyReportViewModel _report;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ApplyReportView" /> class.
    /// </summary>
    public ApplyReportView(ApplyReportViewModel report)
    {
        _report = report;
        DataContext = report;
        InitializeComponent();
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        var text = new StringBuilder().AppendLine("ElementId\tИмя\tПричина\tПодробности");
        foreach (var element in _report.Skipped)
        {
            text.Append(element.ElementId).Append('\t')
                .Append(element.Name).Append('\t')
                .Append(element.Reason).Append('\t')
                .AppendLine(element.Details);
        }

        Clipboard.SetText(text.ToString());
    }
}
