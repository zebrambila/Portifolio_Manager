using PortfolioManager.Domain.Entities;

namespace PortfolioManager.Domain.Repositories;

/// <summary>
/// Repository interface for dividend operations.
/// Defines all contract methods for accessing and manipulating Dividend entities.
/// </summary>
public interface IDividendRepository
{
    /// <summary>
    /// Creates a new dividend record in the repository.
    /// </summary>
    /// <param name="dividend">The dividend to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created dividend.</returns>
    Task<Dividend> CreateAsync(Dividend dividend, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a dividend by its identifier.
    /// </summary>
    /// <param name="id">The dividend identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dividend, or null if not found.</returns>
    Task<Dividend?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all non-deleted dividends.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of dividends.</returns>
    Task<IEnumerable<Dividend>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing dividend record.
    /// </summary>
    /// <param name="dividend">The dividend with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated dividend.</returns>
    Task<Dividend> UpdateAsync(Dividend dividend, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a dividend record by setting IsDeleted = true.
    /// </summary>
    /// <param name="id">The dividend identifier to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the dividend was found and deleted; otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all dividends for a given ticker symbol.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of dividends for the ticker.</returns>
    Task<IEnumerable<Dividend>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates the total dividend value for a given ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The sum of all dividend values for the ticker.</returns>
    Task<decimal> GetTotalDividendByTickerAsync(string ticker, CancellationToken cancellationToken = default);
}
