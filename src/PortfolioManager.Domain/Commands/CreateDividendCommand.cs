using System.ComponentModel.DataAnnotations;

namespace PortfolioManager.Domain.Commands;

/// <summary>
/// Command to create a new dividend record.
/// All validations are performed via Data Annotations (Fail Fast principle).
/// Date validation (≤ today) is performed in the Handler.
/// </summary>
public class CreateDividendCommand
{
    /// <summary>
    /// Gets or sets the ticker symbol of the asset that paid the dividend.
    /// </summary>
    [Required(ErrorMessage = "Ticker is required")]
    [MaxLength(10, ErrorMessage = "Ticker cannot exceed 10 characters")]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Ticker must contain only uppercase letters and numbers")]
    public string Ticker { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the payment date of the dividend.
    /// Validation that date ≤ today is performed in the Handler (Fail Fast).
    /// </summary>
    [Required(ErrorMessage = "Payment date is required")]
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// Gets or sets the dividend value received.
    /// </summary>
    [Required(ErrorMessage = "Dividend value is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Dividend value must be greater than 0")]
    public decimal DividendValue { get; set; }
}
