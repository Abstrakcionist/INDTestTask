namespace INDModule.Revit.Writing;

/// <summary>
///     Hides Revit warnings raised by the numbering transaction and records errors.
/// </summary>
/// <remarks>
///     Writing marks produces a warning for every duplicate, which on a large model means hundreds of dialogs.
///     Warnings are deleted and counted for the summary. Errors cannot be ignored safely, so the transaction is
///     rolled back and the reason is reported.
/// </remarks>
internal sealed class WarningSuppressor : IFailuresPreprocessor
{
    private const int MaximumReportedErrors = 5;
    private readonly List<string> _errors = [];

    public int SuppressedWarnings { get; private set; }

    public string? ErrorSummary => _errors.Count == 0 ? null : string.Join("; ", _errors.Distinct().Take(MaximumReportedErrors));

    public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
    {
        var hasErrors = false;
        foreach (var failure in failuresAccessor.GetFailureMessages())
        {
            if (failure.GetSeverity() == FailureSeverity.Warning)
            {
                failuresAccessor.DeleteWarning(failure);
                SuppressedWarnings++;
                continue;
            }

            hasErrors = true;
            _errors.Add(failure.GetDescriptionText());
        }

        return hasErrors ? FailureProcessingResult.ProceedWithRollBack : FailureProcessingResult.Continue;
    }
}
