using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Tests.Fakes;

/// <summary>
/// Fake implementation of IUnitOfWork for unit testing.
/// Provides in-memory fake repositories.
/// </summary>
public class FakeUnitOfWork : IUnitOfWork
{
    public IAssetTransactionRepository AssetTransactions { get; }

    public IDividendRepository Dividends { get; }

    public IDailyPriceRepository DailyPrices { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakeUnitOfWork"/> class.
    /// </summary>
    public FakeUnitOfWork()
    {
        AssetTransactions = new FakeAssetTransactionRepository();
        Dividends = new FakeDividendRepository();
        DailyPrices = new FakeDailyPriceRepository();
    }

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(1);
    }

    /// <inheritdoc/>
    public Task<bool> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task CommitAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
