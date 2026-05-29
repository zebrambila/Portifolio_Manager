using System.ComponentModel.DataAnnotations;
using PortfolioManager.Domain.Enums;

namespace PortfolioManager.Domain.Commands;

/// <summary>
/// Command to create a new asset transaction.
/// All validations are performed via Data Annotations (Fail Fast principle).
/// </summary>
public class CreateAssetTransactionCommand
{
    /// <summary>
    /// Gets or sets the ticker symbol of the asset.
    /// </summary>
    [Required(ErrorMessage = "Ticker is required")]
    [MaxLength(10, ErrorMessage = "Ticker cannot exceed 10 characters")]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Ticker must contain only uppercase letters and numbers")]
    public string Ticker { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the side of the operation (Buy or Sell). Defaults to Buy.
    /// </summary>
    [Range(0, 1, ErrorMessage = "Operation side must be Buy (1) or Sell (2)")]
    public OperationSide OperationSide { get; set; } = OperationSide.Buy;

    /// <summary>
    /// Gets or sets the quantity of assets in the transaction.
    /// </summary>
    [Required(ErrorMessage = "Quantity is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// Gets or sets the price per unit of the asset.
    /// </summary>
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the custodian/broker name. Defaults to BTG.
    /// </summary>
    [Range(0, 1, ErrorMessage = "Custody must be BTG (1) or Itau (2)")]
    public Custody Custody { get; set; } = Custody.BTG;
}
