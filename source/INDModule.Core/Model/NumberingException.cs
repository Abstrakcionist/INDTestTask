namespace INDModule.Core.Model;

/// <summary>
///     Represents an expected failure whose message is written for the user, for example, when the active document
///     changed before the numbers were applied.
/// </summary>
public sealed class NumberingException : Exception
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingException" /> class.
    /// </summary>
    public NumberingException(string message) : base(message)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingException" /> class with the underlying error.
    /// </summary>
    public NumberingException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
