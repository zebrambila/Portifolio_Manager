using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Enums;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Tests.Fakes;

namespace PortfolioManager.Tests.Unit.Handlers;

/// <summary>
/// Unit tests for CreateDailyPriceHandler.
/// Tests the command handling with Fail Fast principle and business rule validation.
/// </summary>
public class CreateDailyPriceHandlerTests
{
    private readonly CreateDailyPriceHandler _handler;
    private readonly FakeUnitOfWork _unitOfWork;

    public CreateDailyPriceHandlerTests()
    {
        _unitOfWork = new FakeUnitOfWork();
        _handler = new CreateDailyPriceHandler(_unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_AndExistingTransaction_ShouldCreateDailyPrice()
    {
        // Arrange
        // First, create a transaction for AAPL
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        // Now create a daily price for AAPL
        var command = new CreateDailyPriceCommand
        {
            Ticker = "AAPL",
            ClosingDate = DateTime.UtcNow.AddDays(-2).Date,
            ClosingValue = 155.75m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("AAPL", result.Data.Ticker);
        Assert.Equal(155.75m, result.Data.ClosingValue);
    }

    [Fact]
    public async Task HandleAsync_WithoutTransaction_ShouldFail()
    {
        // Arrange
        var command = new CreateDailyPriceCommand
        {
            Ticker = "NONEXISTENT",
            ClosingDate = DateTime.UtcNow.AddDays(-2).Date,
            ClosingValue = 155.75m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("No transactions found", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithFutureClosingDate_ShouldFail()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        var command = new CreateDailyPriceCommand
        {
            Ticker = "AAPL",
            ClosingDate = DateTime.UtcNow.AddDays(5).Date, // Future date
            ClosingValue = 155.75m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("Closing date cannot be in the future", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithDuplicateTickerAndDate_ShouldFail()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        var closingDate = DateTime.UtcNow.AddDays(-2).Date;
        var price1 = DailyPrice.Create("AAPL", closingDate, 155.75m);
        await _unitOfWork.DailyPrices.CreateAsync(price1);

        // Try to create another price for same date
        var command = new CreateDailyPriceCommand
        {
            Ticker = "AAPL",
            ClosingDate = closingDate,
            ClosingValue = 156.00m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldPersistDailyPrice()
    {
        // Arrange
        var transaction = AssetTransaction.Create("PETR4", 200m, 25m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        var command = new CreateDailyPriceCommand
        {
            Ticker = "PETR4",
            ClosingDate = DateTime.UtcNow.AddDays(-5).Date,
            ClosingValue = 26.50m
        };

        // Act
        var result = await _handler.HandleAsync(command);
        var allPrices = await _unitOfWork.DailyPrices.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Single(allPrices);
        Assert.Equal("PETR4", allPrices.First().Ticker);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldConvertTickerToUppercase()
    {
        // Arrange
        var transaction = AssetTransaction.Create("aapl", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        var command = new CreateDailyPriceCommand
        {
            Ticker = "aapl",
            ClosingDate = DateTime.UtcNow.AddDays(-2).Date,
            ClosingValue = 155.75m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("AAPL", result.Data!.Ticker);
    }

    [Fact]
    public async Task HandleAsync_WithTodayClosingDate_ShouldSucceed()
    {
        // Arrange
        var transaction = AssetTransaction.Create("AAPL", 100m, 150m);
        await _unitOfWork.AssetTransactions.CreateAsync(transaction);

        var command = new CreateDailyPriceCommand
        {
            Ticker = "AAPL",
            ClosingDate = DateTime.UtcNow.Date, // Today
            ClosingValue = 155.75m
        };

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(DateTime.UtcNow.Date, result.Data!.ClosingDate);
    }
}
