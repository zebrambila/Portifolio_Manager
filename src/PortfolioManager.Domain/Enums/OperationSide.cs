namespace PortfolioManager.Domain.Enums;

/// <summary>
/// Enum representing the side of an asset transaction operation.
/// </summary>
public enum OperationSide
{
    /// <summary>
    /// Buy operation - acquiring assets.
    /// </summary>
    Buy = 1,

    /// <summary>
    /// Sell operation - liquidating assets.
    /// </summary>
    Sell = 2
}
