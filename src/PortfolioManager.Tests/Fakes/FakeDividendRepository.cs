using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Tests.Fakes;

/// <summary>
/// In-memory fake implementation of IDividendRepository for unit testing.
/// </summary>
public class FakeDividendRepository : IDividendRepository
{
    private readonly List<Dividend> _dividends = new();

    /// <inheritdoc/>
    public Task<Dividend> CreateAsync(Dividend dividend, CancellationToken cancellationToken = default)
    {
        _dividends.Add(dividend);
        return Task.FromResult(dividend);
    }

    /// <inheritdoc/>
    public Task<Dividend?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dividend = _dividends.FirstOrDefault(d => d.Id == id && !d.IsDeleted);
        return Task.FromResult(dividend);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<Dividend>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _dividends.Where(d => !d.IsDeleted).OrderByDescending(d => d.PaymentDate).AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<Dividend> UpdateAsync(Dividend dividend, CancellationToken cancellationToken = default)
    {
        var existing = _dividends.FirstOrDefault(d => d.Id == dividend.Id);
        if (existing != null)
        {
            var index = _dividends.IndexOf(existing);
            _dividends[index] = dividend;
        }

        return Task.FromResult(dividend);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var dividend = _dividends.FirstOrDefault(d => d.Id == id);
        if (dividend == null)
        {
            return Task.FromResult(false);
        }

        dividend.Delete();
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task<IEnumerable<Dividend>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var result = _dividends
            .Where(d => !d.IsDeleted && d.Ticker == ticker.ToUpperInvariant())
            .OrderByDescending(d => d.PaymentDate)
            .AsEnumerable();
        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<decimal> GetTotalDividendByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var total = _dividends
            .Where(d => !d.IsDeleted && d.Ticker == ticker.ToUpperInvariant())
            .Sum(d => d.DividendValue);
        return Task.FromResult(total);
    }
}
