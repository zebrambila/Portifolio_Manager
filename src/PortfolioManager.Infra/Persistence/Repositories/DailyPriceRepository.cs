using Microsoft.EntityFrameworkCore;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Infra.Persistence.Contexts;

namespace PortfolioManager.Infra.Persistence.Repositories;

/// <summary>
/// Entity Framework Core implementation of the DailyPrice repository.
/// </summary>
public class DailyPriceRepository : IDailyPriceRepository
{
    private readonly PortfolioManagerDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="DailyPriceRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public DailyPriceRepository(PortfolioManagerDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<DailyPrice> CreateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default)
    {
        await _context.DailyPrices.AddAsync(dailyPrice, cancellationToken);
        return dailyPrice;
    }

    /// <inheritdoc/>
    public async Task<DailyPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .Where(p => !p.IsDeleted)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DailyPrice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .Where(p => !p.IsDeleted)
            .OrderByDescending(p => p.ClosingDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DailyPrice> UpdateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default)
    {
        _context.DailyPrices.Update(dailyPrice);
        return dailyPrice;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dailyPrice = await _context.DailyPrices
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (dailyPrice == null)
        {
            return false;
        }

        dailyPrice.Delete();
        _context.DailyPrices.Update(dailyPrice);
        return true;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DailyPrice>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .Where(p => !p.IsDeleted && p.Ticker == ticker.ToUpperInvariant())
            .OrderBy(p => p.ClosingDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DailyPrice>> GetByTickerAndDateRangeAsync(
        string ticker,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .Where(p => !p.IsDeleted && 
                   p.Ticker == ticker.ToUpperInvariant() &&
                   p.ClosingDate >= startDate.Date &&
                   p.ClosingDate <= endDate.Date)
            .OrderBy(p => p.ClosingDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DailyPrice?> GetByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .Where(p => !p.IsDeleted && 
                   p.Ticker == ticker.ToUpperInvariant() &&
                   p.ClosingDate == closingDate.Date)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.DailyPrices
            .AnyAsync(p => !p.IsDeleted && 
                     p.Ticker == ticker.ToUpperInvariant() &&
                     p.ClosingDate == closingDate.Date, 
                     cancellationToken);
    }
}
