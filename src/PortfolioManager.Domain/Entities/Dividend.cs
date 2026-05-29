using PortfolioManager.Domain.Constants;

namespace PortfolioManager.Domain.Entities;

/// <summary>
/// Represents a dividend received from an asset.
/// This is an aggregate root managing dividend information.
/// </summary>
public class Dividend
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Dividend"/> class.
    /// Private constructor ensures entities are created via factory methods.
    /// </summary>
    private Dividend(
        Guid id,
        string ticker,
        DateTime paymentDate,
        decimal dividendValue,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy = null,
        bool isDeleted = false)
    {
        Id = id;
        Ticker = ticker;
        PaymentDate = paymentDate;
        DividendValue = dividendValue;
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
    /// Gets the ticker symbol of the asset that paid the dividend.
    /// </summary>
    public string Ticker { get; private set; }

    /// <summary>
    /// Gets the payment date of the dividend.
    /// </summary>
    public DateTime PaymentDate { get; private set; }

    /// <summary>
    /// Gets the dividend value received.
    /// </summary>
    public decimal DividendValue { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this dividend is marked as deleted (soft delete).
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
    /// Gets the user/system that created this dividend record.
    /// </summary>
    public string? CreatedBy { get; private set; }

    /// <summary>
    /// Factory method to create a new <see cref="Dividend"/> instance with validation.
    /// </summary>
    /// <param name="ticker">The ticker symbol of the asset.</param>
    /// <param name="paymentDate">The payment date of the dividend (must be ≤ today).</param>
    /// <param name="dividendValue">The dividend value received.</param>
    /// <param name="createdBy">Optional: the user creating this record.</param>
    /// <returns>A new <see cref="Dividend"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
    public static Dividend Create(
        string ticker,
        DateTime paymentDate,
        decimal dividendValue,
        string? createdBy = null)
    {
        // Fail Fast: Validate inputs
        if (string.IsNullOrWhiteSpace(ticker))
            throw new ArgumentException("Ticker cannot be null or empty.", nameof(ticker));

        if (ticker.Length > 10)
            throw new ArgumentException("Ticker cannot exceed 10 characters.", nameof(ticker));

        if (paymentDate.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("Payment date cannot be in the future.", nameof(paymentDate));

        if (dividendValue <= 0)
            throw new ArgumentException("Dividend value must be greater than 0.", nameof(dividendValue));

        var now = DateTime.UtcNow;

        return new Dividend(
            id: Guid.NewGuid(),
            ticker: ticker.ToUpperInvariant(),
            paymentDate: paymentDate.Date,
            dividendValue: dividendValue,
            createdAt: now,
            updatedAt: now,
            createdBy: createdBy);
    }

    /// <summary>
    /// Updates the dividend details.
    /// </summary>
    /// <param name="paymentDate">The new payment date.</param>
    /// <param name="dividendValue">The new dividend value.</param>
    public void Update(DateTime paymentDate, decimal dividendValue)
    {
        // Fail Fast: Validate inputs
        if (paymentDate.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("Payment date cannot be in the future.", nameof(paymentDate));

        if (dividendValue <= 0)
            throw new ArgumentException("Dividend value must be greater than 0.", nameof(dividendValue));

        PaymentDate = paymentDate.Date;
        DividendValue = dividendValue;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Soft deletes the dividend record.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Restores a soft-deleted dividend record.
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
