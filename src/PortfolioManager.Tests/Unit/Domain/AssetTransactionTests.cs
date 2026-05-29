using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Enums;

namespace PortfolioManager.Tests.Unit.Domain;

/// <summary>
/// Unit tests for the AssetTransaction entity.
/// Tests the factory method, validation, and business logic.
/// </summary>
public class AssetTransactionTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnNewAssetTransaction()
    {
        // Arrange
        var ticker = "AAPL";
        var operationSide = OperationSide.Buy;
        var quantity = 100.5m;
        var price = 150.75m;
        var custody = Custody.BTG;

        // Act
        var transaction = AssetTransaction.Create(ticker, quantity, price, operationSide, custody);

        // Assert
        Assert.NotNull(transaction);
        Assert.Equal(ticker.ToUpperInvariant(), transaction.Ticker);
        Assert.Equal(operationSide, transaction.OperationSide);
        Assert.Equal(quantity, transaction.Quantity);
        Assert.Equal(price, transaction.Price);
        Assert.Equal(custody, transaction.Custody);
        Assert.Equal(quantity * price, transaction.FinancialValue);
        Assert.False(transaction.IsDeleted);
        Assert.NotEqual(Guid.Empty, transaction.Id);
    }

    [Fact]
    public void Create_WithEmptyTicker_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = string.Empty;
        var operationSide = OperationSide.Buy;
        var quantity = 100m;
        var price = 150m;
        var custody = Custody.BTG;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            AssetTransaction.Create(ticker, quantity, price, operationSide, custody));
    }

    [Fact]
    public void Create_WithTickerExceeding10Chars_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "VERYLONGTICKER";
        var operationSide = OperationSide.Buy;
        var quantity = 100m;
        var price = 150m;
        var custody = Custody.BTG;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            AssetTransaction.Create(ticker, quantity, price, operationSide, custody));
    }

    [Fact]
    public void Create_WithZeroQuantity_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var operationSide = OperationSide.Buy;
        var quantity = 0m;
        var price = 150m;
        var custody = Custody.BTG;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            AssetTransaction.Create(ticker, quantity, price, operationSide, custody));
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var operationSide = OperationSide.Buy;
        var quantity = 100m;
        var price = -150m;
        var custody = Custody.BTG;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            AssetTransaction.Create(ticker, quantity, price, operationSide, custody));
    }

    [Fact]
    public void Create_WithValidDefaults_ShouldUseDefaultOperationSideAndCustody()
    {
        // Arrange
        var ticker = "AAPL";
        var quantity = 100m;
        var price = 150m;

        // Act - Create without specifying operationSide and custody (should use defaults)
        var transaction = AssetTransaction.Create(ticker, quantity, price);

        // Assert
        Assert.NotNull(transaction);
        Assert.Equal(OperationSide.Buy, transaction.OperationSide);
        Assert.Equal(Custody.BTG, transaction.Custody);
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateProperties()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        var newOperationSide = OperationSide.Sell;
        var newQuantity = 50m;
        var newPrice = 155m;
        var newCustody = Custody.BTG;

        // Act
        transaction.Update(newOperationSide, newQuantity, newPrice, newCustody);

        // Assert
        Assert.Equal(newOperationSide, transaction.OperationSide);
        Assert.Equal(newQuantity, transaction.Quantity);
        Assert.Equal(newPrice, transaction.Price);
        Assert.Equal(newCustody, transaction.Custody);
        Assert.Equal(newQuantity * newPrice, transaction.FinancialValue);
    }

    [Fact]
    public void Delete_ShouldMarkAsDeleted()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);

        // Act
        transaction.Delete();

        // Assert
        Assert.True(transaction.IsDeleted);
    }

    [Fact]
    public void Restore_ShouldUnmarkAsDeleted()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        transaction.Delete();

        // Act
        transaction.Restore();

        // Assert
        Assert.False(transaction.IsDeleted);
    }

    [Fact]
    public void Create_WithSellOperation_ShouldReturnValidTransaction()
    {
        // Arrange
        var ticker = "PETR4";
        var operationSide = OperationSide.Sell;
        var quantity = 250.75m;
        var price = 25.50m;
        var custody = Custody.BTG;

        // Act
        var transaction = AssetTransaction.Create(ticker, quantity, price, operationSide, custody);

        // Assert
        Assert.NotNull(transaction);
        Assert.Equal(OperationSide.Sell, transaction.OperationSide);
        Assert.Equal(ticker.ToUpperInvariant(), transaction.Ticker);
    }
}
