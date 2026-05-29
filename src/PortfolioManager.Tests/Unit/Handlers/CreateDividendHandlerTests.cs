using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Enums;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Tests.Fakes;

namespace PortfolioManager.Tests.Unit.Handlers;

/// <summary>
/// Unit tests for CreateDividendHandler.
/// Tests the command handling with Fail Fast principle and business rule validation.
/// </summary>
public class CreateDividendHandlerTests
{
    private readonly CreateDividendHandler _handler;
    private readonly FakeUnitOfWork _unitOfWork;

    public CreateDividendHandlerTests()
    {
        _unitOfWork = new FakeUnitOfWork();
        _handler = new CreateDividendHandler(_unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_AndExistingBuyTransaction_ShouldCreateDividend()
    {
        // Arrange
        // First, create a BUY transaction for AAPL
        var buyTransaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(buyTransaction);

        // Now create a dividend for AAPL
        var command = new CreateDividendCommand
        {
            Ticker = "AAPL",
            PaymentDate = DateTime.UtcNow.AddDays(-5).Date,
            DividendValue = 0.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("AAPL", result.Data.Ticker);
        Assert.Equal(0.50m, result.Data.DividendValue);
    }

    [Fact]
    public async Task HandleAsync_WithoutBuyTransaction_ShouldFail()
    {
        // Arrange
        var command = new CreateDividendCommand
        {
            Ticker = "NONEXISTENT",
            PaymentDate = DateTime.UtcNow.AddDays(-5).Date,
            DividendValue = 0.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("No BUY transactions found", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithFuturePaymentDate_ShouldFail()
    {
        // Arrange
        // Create a BUY transaction first
        var buyTransaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(buyTransaction);

        // Try to create dividend with future date
        var command = new CreateDividendCommand
        {
            Ticker = "AAPL",
            PaymentDate = DateTime.UtcNow.AddDays(5).Date, // Future date
            DividendValue = 0.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("Payment date cannot be in the future", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithOnlySelltransaction_ShouldFail()
    {
        // Arrange
        // Create only a SELL transaction (no BUY)
        var sellTransaction = AssetTransaction.Create("AAPL", 50m, 155m, OperationSide.Sell);
        await _unitOfWork.AssetTransactions.CreateAsync(sellTransaction);

        // Try to create dividend
        var command = new CreateDividendCommand
        {
            Ticker = "AAPL",
            PaymentDate = DateTime.UtcNow.AddDays(-5).Date,
            DividendValue = 0.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("No BUY transactions found", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldPersistDividend()
    {
        // Arrange
        var buyTransaction = AssetTransaction.Create("PETR4", 200m, 25m);
        await _unitOfWork.AssetTransactions.CreateAsync(buyTransaction);

        var command = new CreateDividendCommand
        {
            Ticker = "PETR4",
            PaymentDate = DateTime.UtcNow.AddDays(-10).Date,
            DividendValue = 2.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);
        var allDividends = await _unitOfWork.Dividends.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Single(allDividends);
        Assert.Equal("PETR4", allDividends.First().Ticker);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldConvertTickerToUppercase()
    {
        // Arrange
        var buyTransaction = AssetTransaction.Create("aapl",  100m, 150m, OperationSide.Buy, Custody.BTG);
        await _unitOfWork.AssetTransactions.CreateAsync(buyTransaction);

        var command = new CreateDividendCommand
        {
            Ticker = "aapl",
            PaymentDate = DateTime.UtcNow.AddDays(-5).Date,
            DividendValue = 0.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("AAPL", result.Data!.Ticker);
    }
}
