using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Domain.Results;

namespace PortfolioManager.Domain.Handlers;

/// <summary>
/// Handler for creating a new dividend record.
/// Implements Fail Fast principle: validates that the ticker has at least one BUY transaction before persisting.
/// </summary>
public class CreateDividendHandler : ICommandHandler<CreateDividendCommand, GenericCommandResult<Dividend>>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDividendHandler"/> class.
    /// </summary>
    /// <param name="unitOfWork">The unit of work for repository access.</param>
    public CreateDividendHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Handles the create dividend command asynchronously.
    /// </summary>
    /// <param name="command">The command containing dividend details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result containing the created dividend or error message.</returns>
    public async Task<GenericCommandResult<Dividend>> HandleAsync(
        CreateDividendCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Fail Fast: Validate that payment date is not in the future
            if (command.PaymentDate.Date > DateTime.UtcNow.Date)
            {
                return new GenericCommandResult<Dividend>(
                    success: false,
                    message: "Payment date cannot be in the future.");
            }

            // Fail Fast: Check if ticker has any BUY transaction
            var hasAnyBuyTransaction = await _unitOfWork.AssetTransactions
                .ExistsBuyTransactionByTickerAsync(command.Ticker, cancellationToken);

            if (!hasAnyBuyTransaction)
            {
                return new GenericCommandResult<Dividend>(
                    success: false,
                    message: $"Cannot create dividend: No BUY transactions found for ticker '{command.Ticker}'.");
            }

            // Create the entity using the factory method (which validates internally)
            var dividend = Dividend.Create(
                ticker: command.Ticker,
                paymentDate: command.PaymentDate,
                dividendValue: command.DividendValue);

            // Persist the dividend
            var createdDividend = await _unitOfWork.Dividends.CreateAsync(dividend, cancellationToken);

            // Save changes to database
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new GenericCommandResult<Dividend>(
                success: true,
                message: $"Dividend created successfully. Id: {createdDividend.Id}",
                data: createdDividend);
        }
        catch (ArgumentException ex)
        {
            return new GenericCommandResult<Dividend>(
                success: false,
                message: $"Validation error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new GenericCommandResult<Dividend>(
                success: false,
                message: $"An unexpected error occurred: {ex.Message}");
        }
    }
}
