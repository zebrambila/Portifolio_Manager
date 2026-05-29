using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Domain.Results;

namespace PortfolioManager.Domain.Handlers;

/// <summary>
/// Handler for creating a new daily price record.
/// Implements Fail Fast principle: validates business rules (ticker exists, unique constraint, date ≤ today).
/// </summary>
public class CreateDailyPriceHandler : ICommandHandler<CreateDailyPriceCommand, GenericCommandResult<DailyPrice>>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDailyPriceHandler"/> class.
    /// </summary>
    /// <param name="unitOfWork">The unit of work for repository access.</param>
    public CreateDailyPriceHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Handles the create daily price command asynchronously.
    /// </summary>
    /// <param name="command">The command containing daily price details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result containing the created daily price or error message.</returns>
    public async Task<GenericCommandResult<DailyPrice>> HandleAsync(
        CreateDailyPriceCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Fail Fast: Validate that closing date is not in the future
            if (command.ClosingDate.Date > DateTime.UtcNow.Date)
            {
                return new GenericCommandResult<DailyPrice>(
                    success: false,
                    message: "Closing date cannot be in the future.");
            }

            // Fail Fast: Check if ticker has any transaction
            var hasAnyTransaction = await _unitOfWork.AssetTransactions
                .ExistsByTickerAsync(command.Ticker, cancellationToken);

            if (!hasAnyTransaction)
            {
                return new GenericCommandResult<DailyPrice>(
                    success: false,
                    message: $"Cannot create daily price: No transactions found for ticker '{command.Ticker}'.");
            }

            // Fail Fast: Check if a price already exists for this ticker and date (unique constraint)
            var existingPrice = await _unitOfWork.DailyPrices
                .GetByTickerAndDateAsync(command.Ticker, command.ClosingDate, cancellationToken);

            if (existingPrice != null && !existingPrice.IsDeleted)
            {
                return new GenericCommandResult<DailyPrice>(
                    success: false,
                    message: $"A price already exists for ticker '{command.Ticker}' on {command.ClosingDate:yyyy-MM-dd}. Please update the existing record or delete it first.");
            }

            // Create the entity using the factory method (which validates internally)
            var dailyPrice = DailyPrice.Create(
                ticker: command.Ticker,
                closingDate: command.ClosingDate,
                closingValue: command.ClosingValue);

            // Persist the daily price
            var createdPrice = await _unitOfWork.DailyPrices.CreateAsync(dailyPrice, cancellationToken);

            // Save changes to database
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new GenericCommandResult<DailyPrice>(
                success: true,
                message: $"Daily price created successfully. Id: {createdPrice.Id}",
                data: createdPrice);
        }
        catch (ArgumentException ex)
        {
            return new GenericCommandResult<DailyPrice>(
                success: false,
                message: $"Validation error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new GenericCommandResult<DailyPrice>(
                success: false,
                message: $"An unexpected error occurred: {ex.Message}");
        }
    }
}
