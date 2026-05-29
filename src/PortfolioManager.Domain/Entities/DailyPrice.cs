using PortfolioManager.Domain.Constants;

namespace PortfolioManager.Domain.Entities;

/// <summary>
/// Represents the closing price of an asset on a specific day.
/// Used to build historical price charts.
/// </summary>
public class DailyPrice
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DailyPrice"/> class.
    /// Private constructor ensures entities are created via factory methods.
    /// </summary>
    private DailyPrice(
        Guid id,
        string ticker,
        DateTime closingDate,
        decimal closingValue,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy = null,
        bool isDeleted = false)
    {
        Id = id;
        Ticker = ticker;
        ClosingDate = closingDate;
        ClosingValue = closingValue;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        CreatedBy = createdBy ?? ApplicationConstants.DefaultSystemUser;
        IsDeleted = isDeleted;
    }

    /// <summary>
    /// Gets the unique identifier.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the ticker symbol of the asset.
    /// </summary>
    public string Ticker { get; private set; }

    /// <summary>
    /// Gets the closing date (date only, no time component).
    /// </summary>
    public DateTime ClosingDate { get; private set; }

    /// <summary>
    /// Gets the closing price value on the specified date.
    /// </summary>
    public decimal ClosingValue { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this price record is marked as deleted (soft delete).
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
    /// Gets the user/system that created this price record.
    /// </summary>
    public string? CreatedBy { get; private set; }

    /// <summary>
    /// Factory method to create a new <see cref="DailyPrice"/> instance with validation.
    /// </summary>
    /// <param name="ticker">The ticker symbol of the asset.</param>
    /// <param name="closingDate">The closing date (must be ≤ today).</param>
    /// <param name="closingValue">The closing price value.</param>
    /// <param name="createdBy">Optional: the user creating this record.</param>
    /// <returns>A new <see cref="DailyPrice"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
    public static DailyPrice Create(
        string ticker,
        DateTime closingDate,
        decimal closingValue,
        string? createdBy = null)
    {
        // Fail Fast: Validate inputs
        if (string.IsNullOrWhiteSpace(ticker))
            throw new ArgumentException("Ticker cannot be null or empty.", nameof(ticker));

        if (ticker.Length > 10)
            throw new ArgumentException("Ticker cannot exceed 10 characters.", nameof(ticker));

        if (closingDate.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("Closing date cannot be in the future.", nameof(closingDate));

        if (closingValue <= 0)
            throw new ArgumentException("Closing value must be greater than 0.", nameof(closingValue));

        var now = DateTime.UtcNow;

        return new DailyPrice(
            id: Guid.NewGuid(),
            ticker: ticker.ToUpperInvariant(),
            closingDate: closingDate.Date,
            closingValue: closingValue,
            createdAt: now,
            updatedAt: now,
            createdBy: createdBy);
    }

    /// <summary>
    /// Updates the daily price details.
    /// </summary>
    /// <param name="closingValue">The new closing value.</param>
    public void Update(decimal closingValue)
    {
        // Fail Fast: Validate input
        if (closingValue <= 0)
            throw new ArgumentException("Closing value must be greater than 0.", nameof(closingValue));

        ClosingValue = closingValue;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Soft deletes the price record.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Restores a soft-deleted price record.
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
