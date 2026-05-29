using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Enums;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Tests.Fakes;

namespace PortfolioManager.Tests.Unit.Handlers;

/// <summary>
/// Unit tests for CreateAssetTransactionHandler.
/// Tests the command handling with Fail Fast principle and validation.
/// </summary>
public class CreateAssetTransactionHandlerTests
{
    private readonly CreateAssetTransactionHandler _handler;
    private readonly FakeUnitOfWork _unitOfWork;

    public CreateAssetTransactionHandlerTests()
    {
        _unitOfWork = new FakeUnitOfWork();
        _handler = new CreateAssetTransactionHandler(_unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldCreateAssetTransaction()
    {
        // Arrange
        var command = new CreateAssetTransactionCommand
        {
            Ticker = "AAPL",
            OperationSide = OperationSide.Buy,
            Quantity = 100.5m,
            Price = 150.75m,
            Custody = Custody.BTG
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("AAPL", result.Data.Ticker);
        Assert.Equal(OperationSide.Buy, result.Data.OperationSide);
        Assert.Equal(100.5m, result.Data.Quantity);
        Assert.Equal(150.75m, result.Data.Price);
        Assert.Equal(Custody.BTG, result.Data.Custody);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldPersistTransaction()
    {
        // Arrange
        var command = new CreateAssetTransactionCommand
        {
            Ticker = "PETR4",
            OperationSide = OperationSide.Sell,
            Quantity = 50m,
            Price = 25.50m,
            Custody = Custody.BTG
        };

        // Act
        var result = await _handler.HandleAsync(command);
        var allTransactions = await _unitOfWork.AssetTransactions.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Single(allTransactions);
        Assert.Equal("PETR4", allTransactions.First().Ticker);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldReturnCorrectFinancialValue()
    {
        // Arrange
        var command = new CreateAssetTransactionCommand
        {
            Ticker = "AAPL",
            OperationSide = OperationSide.Buy,
            Quantity = 100m,
            Price = 150m,
            Custody = Custody.BTG
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(15000m, result.Data!.FinancialValue);
    }

    [Fact]
    public async Task HandleAsync_WithMultipleValidCommands_ShouldPersistAllTransactions()
    {
        // Arrange
        var command1 = new CreateAssetTransactionCommand
        {
            Ticker = "AAPL",
            OperationSide = OperationSide.Buy,
            Quantity = 100m,
            Price = 150m,
            Custody = Custody.BTG
        };

        var command2 = new CreateAssetTransactionCommand
        {
            Ticker = "MSFT",
            OperationSide = OperationSide.Buy,
            Quantity = 50m,
            Price = 300m,
            Custody = Custody.BTG
        };

        // Act
        var result1 = await _handler.HandleAsync(command1);
        var result2 = await _handler.HandleAsync(command2);
        var allTransactions = await _unitOfWork.AssetTransactions.GetAllAsync();

        // Assert
        Assert.True(result1.Success);
        Assert.True(result2.Success);
        Assert.Equal(2, allTransactions.Count());
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldConvertTickerToUppercase()
    {
        // Arrange
        var command = new CreateAssetTransactionCommand
        {
            Ticker = "aapl",
            OperationSide = OperationSide.Buy,
            Quantity = 100m,
            Price = 150m,
            Custody = Custody.BTG
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("AAPL", result.Data!.Ticker);
    }
}
