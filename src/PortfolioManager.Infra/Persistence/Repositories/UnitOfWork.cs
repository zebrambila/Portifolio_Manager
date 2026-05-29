using Microsoft.EntityFrameworkCore.Storage;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Infra.Persistence.Contexts;

namespace PortfolioManager.Infra.Persistence.Repositories;

/// <summary>
/// Implementation of the Unit of Work pattern using Entity Framework Core.
/// Coordinates multiple repository operations and manages transactions.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly PortfolioManagerDbContext _context;
    private IDbContextTransaction? _transaction;

    private IAssetTransactionRepository? _assetTransactionRepository;
    private IDividendRepository? _dividendRepository;
    private IDailyPriceRepository? _dailyPriceRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public UnitOfWork(PortfolioManagerDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public IAssetTransactionRepository AssetTransactions
    {
        get { return _assetTransactionRepository ??= new AssetTransactionRepository(_context); }
    }

    /// <inheritdoc/>
    public IDividendRepository Dividends
    {
        get { return _dividendRepository ??= new DividendRepository(_context); }
    }

    /// <inheritdoc/>
    public IDailyPriceRepository DailyPrices
    {
        get { return _dailyPriceRepository ??= new DailyPriceRepository(_context); }
    }

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return _transaction != null;
    }

    /// <inheritdoc/>
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <inheritdoc/>
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }

        await _context.DisposeAsync();
    }
}
