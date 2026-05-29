using System.ComponentModel.DataAnnotations;

namespace PortfolioManager.Domain.Commands;

/// <summary>
/// Command to create a new daily price record.
/// All validations are performed via Data Annotations (Fail Fast principle).
/// Date validation (≤ today) is performed in the Handler.
/// </summary>
public class CreateDailyPriceCommand
{
    /// <summary>
    /// Gets or sets the ticker symbol of the asset.
    /// </summary>
    [Required(ErrorMessage = "Ticker is required")]
    [MaxLength(10, ErrorMessage = "Ticker cannot exceed 10 characters")]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Ticker must contain only uppercase letters and numbers")]
    public string Ticker { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the closing date of the price record.
    /// Validation that date ≤ today is performed in the Handler (Fail Fast).
    /// </summary>
    [Required(ErrorMessage = "Closing date is required")]
    public DateTime ClosingDate { get; set; }

    /// <summary>
    /// Gets or sets the closing price value.
    /// </summary>
    [Required(ErrorMessage = "Closing value is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Closing value must be greater than 0")]
    public decimal ClosingValue { get; set; }
}
