namespace INDModule.Core.Ordering;

/// <summary>
///     Provides the ordering strategy for each <see cref="OrderingKind" />.
/// </summary>
public interface IOrderingStrategyProvider
{
    /// <summary>
    ///     Gets the strategy that produces the specified order.
    /// </summary>
    ISpatialOrderingStrategy Get(OrderingKind kind);
}
