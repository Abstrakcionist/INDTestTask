namespace INDModule.Core.Ordering;

/// <summary>
///     Defines the order in which elements of a level are numbered.
/// </summary>
public enum OrderingKind
{
    /// <summary>
    ///     Rows from top to bottom of the plan, elements of a row from left to right.
    /// </summary>
    RowsTopToBottom,

    /// <summary>
    ///     Columns from left to right of the plan, elements of a column from top to bottom.
    /// </summary>
    ColumnsLeftToRight
}
