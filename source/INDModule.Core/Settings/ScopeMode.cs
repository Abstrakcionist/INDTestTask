namespace INDModule.Core.Settings;

/// <summary>
///     Defines which elements are numbered.
/// </summary>
public enum ScopeMode
{
    /// <summary>
    ///     The elements visible in the table after the search filter.
    /// </summary>
    VisibleInTable,

    /// <summary>
    ///     The elements selected in the Revit model.
    /// </summary>
    SelectedInModel
}
