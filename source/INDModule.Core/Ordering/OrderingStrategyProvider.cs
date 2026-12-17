namespace INDModule.Core.Ordering;

/// <summary>
///     Provides the ordering strategies registered in the application.
/// </summary>
public sealed class OrderingStrategyProvider : IOrderingStrategyProvider
{
    private readonly Dictionary<OrderingKind, ISpatialOrderingStrategy> _strategies;

    /// <summary>
    ///     Initializes a new instance of the <see cref="OrderingStrategyProvider" /> class with the built-in strategies.
    /// </summary>
    public OrderingStrategyProvider() : this([BandSweepOrderingStrategy.RowsTopToBottom, BandSweepOrderingStrategy.ColumnsLeftToRight])
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="OrderingStrategyProvider" /> class with the specified strategies.
    /// </summary>
    public OrderingStrategyProvider(IEnumerable<ISpatialOrderingStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(strategy => strategy.Kind);
    }

    /// <inheritdoc />
    public ISpatialOrderingStrategy Get(OrderingKind kind)
    {
        return _strategies.TryGetValue(kind, out var strategy)
            ? strategy
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "The ordering strategy is not registered.");
    }
}
