using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Tests.Fakes;

/// <summary>
/// In-memory fake implementation of IDailyPriceRepository for unit testing.
/// </summary>
public class FakeDailyPriceRepository : IDailyPriceRepository
{
    private readonly List<DailyPrice> _prices = new();

    /// <inheritdoc/>
    public Task<DailyPrice> CreateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default)
    {
        _prices.Add(dailyPrice);
        return Task.FromResult(dailyPrice);
    }

    /// <inheritdoc/>
    public Task<DailyPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var price = _prices.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
        return Task.FromResult(price);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<DailyPrice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _prices.Where(p => !p.IsDeleted).OrderByDescending(p => p.ClosingDate).AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<DailyPrice> UpdateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default)
    {
        var existing = _prices.FirstOrDefault(p => p.Id == dailyPrice.Id);
        if (existing != null)
        {
            var index = _prices.IndexOf(existing);
            _prices[index] = dailyPrice;
        }

        return Task.FromResult(dailyPrice);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var price = _prices.FirstOrDefault(p => p.Id == id);
        if (price == null)
        {
            return Task.FromResult(false);
        }

        price.Delete();
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<DailyPrice>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var result = _prices
            .Where(p => !p.IsDeleted && p.Ticker == ticker.ToUpperInvariant())
            .OrderBy(p => p.ClosingDate)
            .AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<DailyPrice>> GetByTickerAndDateRangeAsync(
        string ticker,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var result = _prices
            .Where(p => !p.IsDeleted &&
                   p.Ticker == ticker.ToUpperInvariant() &&
                   p.ClosingDate >= startDate.Date &&
                   p.ClosingDate <= endDate.Date)
            .OrderBy(p => p.ClosingDate)
            .AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<DailyPrice?> GetByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default)
    {
        var price = _prices.FirstOrDefault(p => !p.IsDeleted &&
                                              p.Ticker == ticker.ToUpperInvariant() &&
                                              p.ClosingDate == closingDate.Date);
        return Task.FromResult(price);
    }

    /// <inheritdoc/>
    public Task<bool> ExistsByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default)
    {
        var exists = _prices.Any(p => !p.IsDeleted &&
                                     p.Ticker == ticker.ToUpperInvariant() &&
                                     p.ClosingDate == closingDate.Date);
        return Task.FromResult(exists);
    }
}
