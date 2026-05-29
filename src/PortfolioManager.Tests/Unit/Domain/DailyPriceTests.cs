using PortfolioManager.Domain.Entities;

namespace PortfolioManager.Tests.Unit.Domain;

/// <summary>
/// Unit tests for the DailyPrice entity.
/// Tests the factory method, validation, and business logic.
/// </summary>
public class DailyPriceTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnNewDailyPrice()
    {
        // Arrange
        var ticker = "AAPL";
        var closingDate = DateTime.UtcNow.AddDays(-2).Date;
        var closingValue = 150.75m;

        // Act
        var dailyPrice = DailyPrice.Create(ticker, new DateTime(closingDate.Year, closingDate.Month, closingDate.Day), closingValue);

        // Assert
        Assert.NotNull(dailyPrice);
        Assert.Equal(ticker.ToUpperInvariant(), dailyPrice.Ticker);
        Assert.Equal(closingValue, dailyPrice.ClosingValue);
        Assert.Equal(closingDate, dailyPrice.ClosingDate);
        Assert.False(dailyPrice.IsDeleted);
        Assert.NotEqual(Guid.Empty, dailyPrice.Id);
    }

    [Fact]
    public void Create_WithEmptyTicker_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = string.Empty;
        var closingDate = DateTime.UtcNow.Date;
        var closingValue = 150.75m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            DailyPrice.Create(ticker, closingDate, closingValue));
    }

    [Fact]
    public void Create_WithFutureClosingDate_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var closingDate = DateTime.UtcNow.AddDays(3).Date;
        var closingValue = 150.75m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            DailyPrice.Create(ticker, closingDate, closingValue));
    }

    [Fact]
    public void Create_WithZeroClosingValue_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var closingDate = DateTime.UtcNow.Date;
        var closingValue = 0m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            DailyPrice.Create(ticker, closingDate, closingValue));
    }

    [Fact]
    public void Create_WithNegativeClosingValue_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var closingDate = DateTime.UtcNow.Date;
        var closingValue = -150.75m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            DailyPrice.Create(ticker, closingDate, closingValue));
    }

    [Fact]
    public void Update_WithValidValue_ShouldUpdateClosingValue()
    {
        // Arrange
        var dailyPrice = DailyPrice.Create("AAPL", DateTime.UtcNow.AddDays(-5).Date, 150m);
        var newClosingValue = 155.50m;

        // Act
        dailyPrice.Update(newClosingValue);

        // Assert
        Assert.Equal(newClosingValue, dailyPrice.ClosingValue);
    }

    [Fact]
    public void Delete_ShouldMarkAsDeleted()
    {
        // Arrange
        var dailyPrice = DailyPrice.Create("AAPL", DateTime.UtcNow.AddDays(-5).Date, 150m);

        // Act
        dailyPrice.Delete();

        // Assert
        Assert.True(dailyPrice.IsDeleted);
    }

    [Fact]
    public void Restore_ShouldUnmarkAsDeleted()
    {
        // Arrange
        var dailyPrice = DailyPrice.Create("AAPL", DateTime.UtcNow.AddDays(-5).Date, 150m);
        dailyPrice.Delete();

        // Act
        dailyPrice.Restore();

        // Assert
        Assert.False(dailyPrice.IsDeleted);
    }

    [Fact]
    public void Create_WithTodayClosingDate_ShouldReturnValidDailyPrice()
    {
        // Arrange
        var ticker = "PETR4";
        var closingDate = DateTime.UtcNow.Date;
        var closingValue = 25.75m;

        // Act
        var dailyPrice = DailyPrice.Create(ticker, closingDate, closingValue);

        // Assert
        Assert.NotNull(dailyPrice);
        Assert.Equal(closingDate, dailyPrice.ClosingDate);
    }
}
