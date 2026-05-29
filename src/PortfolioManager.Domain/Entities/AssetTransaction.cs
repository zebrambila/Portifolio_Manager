using PortfolioManager.Domain.Constants;
using PortfolioManager.Domain.Enums;

namespace PortfolioManager.Domain.Entities;

/// <summary>
/// Represents a single asset transaction (buy or sell operation).
/// This is the main aggregate root for managing investment transactions.
/// </summary>
public class AssetTransaction
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssetTransaction"/> class.
    /// Private constructor ensures entities are created via factory methods.
    /// </summary>
    private AssetTransaction(
        Guid id,
        string ticker,
        OperationSide operationSide,
        decimal quantity,
        decimal price,
        Custody custody,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy = null,
        bool isDeleted = false)
    {
        Id = id;
        Ticker = ticker;
        OperationSide = operationSide;
        Quantity = quantity;
        Price = price;
        Custody = custody;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        CreatedBy = createdBy;
        IsDeleted = isDeleted;
    }

    /// <summary>
    /// Gets the unique identifier.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the ticker symbol (e.g., AAPL, PETR4).
    /// </summary>
    public string Ticker { get; private set; }

    /// <summary>
    /// Gets the side of the operation (Buy or Sell).
    /// </summary>
    public OperationSide OperationSide { get; private set; }

    /// <summary>
    /// Gets the quantity of assets in the transaction.
    /// </summary>
    public decimal Quantity { get; private set; }

    /// <summary>
    /// Gets the price per unit of the asset.
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// Gets the financial value (Quantity × Price). Read-only, calculated property.
    /// </summary>
    public decimal FinancialValue => Quantity * Price;

    /// <summary>
    /// Gets the custodian/broker name (e.g., Brokerage Corp).
    /// </summary>
    public Custody Custody { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this transaction is marked as deleted (soft delete).
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Gets the creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Gets the user/system that created this transaction.
    /// </summary>
    public string? CreatedBy { get; private set; }

    /// <summary>
    /// Factory method to create a new <see cref="AssetTransaction"/> instance with validation.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="quantity">The quantity of assets.</param>
    /// <param name="price">The price per unit.</param>
    /// <param name="operationSide">The side of the operation. Defaults to Buy.</param>
    /// <param name="custody">The custodian/broker name. Defaults to BTG.</param>
    /// <param name="createdBy">Optional: the user creating this transaction.</param>
    /// <returns>A new <see cref="AssetTransaction"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
    public static AssetTransaction Create(
        string ticker,
        decimal quantity,
        decimal price,
        OperationSide operationSide = OperationSide.Buy,
        Custody custody = Custody.BTG,
        string? createdBy = null)
    {
        // Fail Fast: Validate inputs
        if (string.IsNullOrWhiteSpace(ticker))
            throw new ArgumentException("Ticker cannot be null or empty.", nameof(ticker));

        if (ticker.Length > 10)
            throw new ArgumentException("Ticker cannot exceed 10 characters.", nameof(ticker));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0.", nameof(quantity));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than 0.", nameof(price));

        var now = DateTime.UtcNow;

        return new AssetTransaction(
            id: Guid.NewGuid(),
            ticker: ticker.ToUpperInvariant(),
            operationSide: operationSide,
            quantity: quantity,
            price: price,
            custody: custody,
            createdAt: now,
            updatedAt: now,
            createdBy: createdBy ?? ApplicationConstants.DefaultSystemUser);
    }

    /// <summary>
    /// Updates the transaction details.
    /// </summary>
    /// <param name="operationSide">The new operation side.</param>
    /// <param name="quantity">The new quantity.</param>
    /// <param name="price">The new price.</param>
    /// <param name="custody">The new custody.</param>
    public void Update(
        OperationSide operationSide,
        decimal quantity,
        decimal price,
        Custody custody)
    {
        // Fail Fast: Validate inputs
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0.", nameof(quantity));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than 0.", nameof(price));

        OperationSide = operationSide;
        Quantity = quantity;
        Price = price;
        Custody = custody;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Soft deletes the transaction by marking it as deleted.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Restores a soft-deleted transaction.
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
