using Microsoft.EntityFrameworkCore;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Enums;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Infra.Persistence.Contexts;

namespace PortfolioManager.Infra.Persistence.Repositories;

/// <summary>
/// Entity Framework Core implementation of the AssetTransaction repository.
/// </summary>
public class AssetTransactionRepository : IAssetTransactionRepository
{
    private readonly PortfolioManagerDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetTransactionRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public AssetTransactionRepository(PortfolioManagerDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<AssetTransaction> CreateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.AssetTransactions.AddAsync(transaction, cancellationToken);
        return transaction;
    }

    /// <inheritdoc/>
    public async Task<AssetTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .Where(t => !t.IsDeleted)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<AssetTransaction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .Where(t => !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AssetTransaction> UpdateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default)
    {
        _context.AssetTransactions.Update(transaction);
        return transaction;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await _context.AssetTransactions
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (transaction == null)
        {
            return false;
        }

        transaction.Delete();
        _context.AssetTransactions.Update(transaction);
        return true;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<AssetTransaction>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .Where(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant())
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<AssetTransaction>> GetBuyTransactionsByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .Where(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant() && t.OperationSide == OperationSide.Buy)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .AnyAsync(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant(), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsBuyTransactionByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.AssetTransactions
            .AnyAsync(t => !t.IsDeleted && t.Ticker == ticker.ToUpperInvariant() && t.OperationSide == OperationSide.Buy, cancellationToken);
    }
}
