using PortfolioManager.Domain.Entities;

namespace PortfolioManager.Domain.Repositories;

/// <summary>
/// Repository interface for daily price operations.
/// Defines all contract methods for accessing and manipulating DailyPrice entities.
/// </summary>
public interface IDailyPriceRepository
{
    /// <summary>
    /// Creates a new daily price record in the repository.
    /// </summary>
    /// <param name="dailyPrice">The daily price to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created daily price.</returns>
    Task<DailyPrice> CreateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a daily price record by its identifier.
    /// </summary>
    /// <param name="id">The daily price identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The daily price, or null if not found.</returns>
    Task<DailyPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all non-deleted daily price records.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of daily prices.</returns>
    Task<IEnumerable<DailyPrice>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing daily price record.
    /// </summary>
    /// <param name="dailyPrice">The daily price with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated daily price.</returns>
    Task<DailyPrice> UpdateAsync(DailyPrice dailyPrice, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a daily price record by setting IsDeleted = true.
    /// </summary>
    /// <param name="id">The daily price identifier to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the daily price was found and deleted; otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all daily prices for a given ticker symbol, ordered by date.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of daily prices for the ticker, ordered by closing date (ascending).</returns>
    Task<IEnumerable<DailyPrice>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves daily prices for a given ticker within a date range.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="startDate">The start date (inclusive).</param>
    /// <param name="endDate">The end date (inclusive).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of daily prices within the date range, ordered by closing date (ascending).</returns>
    Task<IEnumerable<DailyPrice>> GetByTickerAndDateRangeAsync(
        string ticker,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a daily price for a specific ticker and date.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="closingDate">The closing date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The daily price, or null if not found.</returns>
    Task<DailyPrice?> GetByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a daily price exists for a given ticker and date.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="closingDate">The closing date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a daily price exists for the ticker and date; otherwise false.</returns>
    Task<bool> ExistsByTickerAndDateAsync(
        string ticker,
        DateTime closingDate,
        CancellationToken cancellationToken = default);
}
