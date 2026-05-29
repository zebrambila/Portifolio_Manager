using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Enums;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Tests.Fakes;

/// <summary>
/// In-memory fake implementation of IAssetTransactionRepository for unit testing.
/// </summary>
public class FakeAssetTransactionRepository : IAssetTransactionRepository
{
    private readonly List<AssetTransaction> _transactions = new();

    /// <inheritdoc/>
    public Task<AssetTransaction> CreateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default)
    {
        _transactions.Add(transaction);
        return Task.FromResult(transaction);
    }

    /// <inheritdoc/>
    public Task<AssetTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = _transactions.FirstOrDefault(t => t.Id == id && !t.IsDeleted);
        return Task.FromResult(transaction);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<AssetTransaction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _transactions.Where(t => !t.IsDeleted).OrderByDescending(t => t.CreatedAt).AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<AssetTransaction> UpdateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default)
    {
        var existing = _transactions.FirstOrDefault(t => t.Id == transaction.Id);
        if (existing != null)
        {
            var index = _transactions.IndexOf(existing);
            _transactions[index] = transaction;
        }

        return Task.FromResult(transaction);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = _transactions.FirstOrDefault(t => t.Id == id);
        if (transaction == null)
        {
            return Task.FromResult(false);
        }

        transaction.Delete();
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<AssetTransaction>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var result = _transactions
            .Where(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant())
            .OrderByDescending(t => t.CreatedAt)
            .AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<AssetTransaction>> GetBuyTransactionsByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var result = _transactions
            .Where(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant() && t.OperationSide == OperationSide.Buy)
            .OrderByDescending(t => t.CreatedAt)
            .AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<bool> ExistsByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var exists = _transactions.Any(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant());
        return Task.FromResult(exists);
    }

    /// <inheritdoc/>
    public Task<bool> ExistsBuyTransactionByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var exists = _transactions.Any(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant() && t.OperationSide == OperationSide.Buy);
        return Task.FromResult(exists);
    }
}
