using INDModule.Core.Numbering;
using INDModule.Core.Writing;

namespace INDModule.Core.Model;

/// <summary>
///     Represents a request to write new numbers to the model.
/// </summary>
/// <param name="DocumentToken">The document the numbers were prepared for.</param>
/// <param name="CategoryKey">The key of the numbered category.</param>
/// <param name="Assignments">The new numbers of the elements in the scope.</param>
/// <param name="ConflictPolicy">The policy for conflicting numbers.</param>
public sealed record ApplyRequest(
    Guid DocumentToken,
    string CategoryKey,
    IReadOnlyList<NumberAssignment> Assignments,
    ConflictPolicyKind ConflictPolicy);
