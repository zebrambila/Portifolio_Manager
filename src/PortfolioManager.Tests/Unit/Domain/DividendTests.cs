using PortfolioManager.Domain.Entities;

namespace PortfolioManager.Tests.Unit.Domain;

/// <summary>
/// Unit tests for the Dividend entity.
/// Tests the factory method, validation, and business logic.
/// </summary>
public class DividendTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnNewDividend()
    {
        // Arrange
        var ticker = "AAPL";
        var paymentDate = DateTime.UtcNow.AddDays(-5).Date;
        var dividendValue = 0.50m;

        // Act
        var dividend = Dividend.Create(ticker, new DateTime(paymentDate.Year, paymentDate.Month, paymentDate.Day), dividendValue);

        // Assert
        Assert.NotNull(dividend);
        Assert.Equal(ticker.ToUpperInvariant(), dividend.Ticker);
        Assert.Equal(dividendValue, dividend.DividendValue);
        Assert.False(dividend.IsDeleted);
        Assert.NotEqual(Guid.Empty, dividend.Id);
    }

    [Fact]
    public void Create_WithEmptyTicker_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = string.Empty;
        var paymentDate = DateTime.UtcNow.Date;
        var dividendValue = 0.50m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Dividend.Create(ticker, paymentDate, dividendValue));
    }

    [Fact]
    public void Create_WithFuturePaymentDate_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var paymentDate = DateTime.UtcNow.AddDays(5).Date;
        var dividendValue = 0.50m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Dividend.Create(ticker, paymentDate, dividendValue));
    }

    [Fact]
    public void Create_WithZeroDividendValue_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var paymentDate = DateTime.UtcNow.Date;
        var dividendValue = 0m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Dividend.Create(ticker, paymentDate, dividendValue));
    }

    [Fact]
    public void Create_WithNegativeDividendValue_ShouldThrowArgumentException()
    {
        // Arrange
        var ticker = "AAPL";
        var paymentDate = DateTime.UtcNow.Date;
        var dividendValue = -1.50m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Dividend.Create(ticker, paymentDate, dividendValue));
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateProperties()
    {
        // Arrange
        var dividend = Dividend.Create("AAPL", DateTime.UtcNow.AddDays(-10).Date, 0.50m);
        var newPaymentDate = DateTime.UtcNow.AddDays(-5).Date;
        var newDividendValue = 0.75m;

        // Act
        dividend.Update(newPaymentDate, newDividendValue);

        // Assert
        Assert.Equal(newPaymentDate, dividend.PaymentDate);
        Assert.Equal(newDividendValue, dividend.DividendValue);
    }

    [Fact]
    public void Delete_ShouldMarkAsDeleted()
    {
        // Arrange
        var dividend = Dividend.Create("AAPL", DateTime.UtcNow.AddDays(-5).Date, 0.50m);

        // Act
        dividend.Delete();

        // Assert
        Assert.True(dividend.IsDeleted);
    }

    [Fact]
    public void Restore_ShouldUnmarkAsDeleted()
    {
        // Arrange
        var dividend = Dividend.Create("AAPL", DateTime.UtcNow.AddDays(-5).Date, 0.50m);
        dividend.Delete();

        // Act
        dividend.Restore();

        // Assert
        Assert.False(dividend.IsDeleted);
    }

    [Fact]
    public void Create_WithTodayPaymentDate_ShouldReturnValidDividend()
    {
        // Arrange
        var ticker = "PETR4";
        var paymentDate = DateTime.UtcNow.Date;
        var dividendValue = 2.50m;

        // Act
        var dividend = Dividend.Create(ticker, paymentDate, dividendValue);

        // Assert
        Assert.NotNull(dividend);
        Assert.Equal(paymentDate, dividend.PaymentDate);
    }
}
