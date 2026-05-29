using PortfolioManager.Domain.Entities;

namespace PortfolioManager.Domain.Repositories;

/// <summary>
/// Repository interface for asset transaction operations.
/// Defines all contract methods for accessing and manipulating AssetTransaction entities.
/// </summary>
public interface IAssetTransactionRepository
{
    /// <summary>
    /// Creates a new asset transaction in the repository.
    /// </summary>
    /// <param name="transaction">The transaction to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created transaction.</returns>
    Task<AssetTransaction> CreateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an asset transaction by its identifier.
    /// </summary>
    /// <param name="id">The transaction identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The transaction, or null if not found.</returns>
    Task<AssetTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all non-deleted asset transactions.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of transactions.</returns>
    Task<IEnumerable<AssetTransaction>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing asset transaction.
    /// </summary>
    /// <param name="transaction">The transaction with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated transaction.</returns>
    Task<AssetTransaction> UpdateAsync(AssetTransaction transaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes an asset transaction by setting IsDeleted = true.
    /// </summary>
    /// <param name="id">The transaction identifier to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the transaction was found and deleted; otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all transactions for a given ticker symbol.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of transactions for the ticker.</returns>
    Task<IEnumerable<AssetTransaction>> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all BUY transactions for a given ticker symbol.
    /// Used for validation when creating dividends or checking holdings.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of BUY transactions for the ticker.</returns>
    Task<IEnumerable<AssetTransaction>> GetBuyTransactionsByTickerAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if any transaction exists for a given ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if at least one transaction exists for the ticker; otherwise false.</returns>
    Task<bool> ExistsByTickerAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if any BUY transaction exists for a given ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if at least one BUY transaction exists for the ticker; otherwise false.</returns>
    Task<bool> ExistsBuyTransactionByTickerAsync(string ticker, CancellationToken cancellationToken = default);
}
