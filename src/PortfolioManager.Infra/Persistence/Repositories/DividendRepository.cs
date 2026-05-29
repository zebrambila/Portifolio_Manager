using Microsoft.EntityFrameworkCore;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Infra.Persistence.Contexts;

namespace PortfolioManager.Infra.Persistence.Repositories;

/// <summary>
/// Entity Framework Core implementation of the Dividend repository.
/// </summary>
public class DividendRepository : IDividendRepository
{
    private readonly PortfolioManagerDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="DividendRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public DividendRepository(PortfolioManagerDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<Dividend> CreateAsync(Dividend dividend, CancellationToken cancellationToken = default)
    {
        await _context.Dividends.AddAsync(dividend, cancellationToken);
        return dividend;
    }

    /// <inheritdoc/>
    public async Task<Dividend?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Dividends
            .Where(d => !d.IsDeleted)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Dividend>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Dividends
            .Where(d => !d.IsDeleted)
            .OrderByDescending(d => d.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Dividend> UpdateAsync(Dividend dividend, CancellationToken cancellationToken = default)
    {
        _context.Dividends.Update(dividend);
        return dividend;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dividend = await _context.Dividends
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        if (dividend == null)
        {
            return false;
        }

        dividend.Delete();
        _context.Dividends.Update(dividend);
        return true;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Dividend>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.Dividends
            .Where(d => !d.IsDeleted && d.Ticker == ticker.ToUpperInvariant())
            .OrderByDescending(d => d.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<decimal> GetTotalDividendByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.Dividends
            .Where(d => !d.IsDeleted && d.Ticker == ticker.ToUpperInvariant())
            .SumAsync(d => d.DividendValue, cancellationToken);
    }
}
