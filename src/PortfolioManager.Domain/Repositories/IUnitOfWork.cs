namespace PortfolioManager.Domain.Repositories;

/// <summary>
/// Unit of Work pattern interface.
/// Manages transaction scope and coordinates multiple repository operations.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>
    /// Gets the asset transaction repository.
    /// </summary>
    IAssetTransactionRepository AssetTransactions { get; }

    /// <summary>
    /// Gets the dividend repository.
    /// </summary>
    IDividendRepository Dividends { get; }

    /// <summary>
    /// Gets the daily price repository.
    /// </summary>
    IDailyPriceRepository DailyPrices { get; }

    /// <summary>
    /// Saves all changes made in this unit of work to the database asynchronously.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of entities written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the transaction was started successfully.</returns>
    Task<bool> BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current database transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A completed task.</returns>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current database transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A completed task.</returns>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
