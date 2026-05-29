using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Domain.Results;

namespace PortfolioManager.Domain.Handlers;

/// <summary>
/// Handler for creating a new asset transaction.
/// Implements Fail Fast principle: validates business rules before persisting.
/// </summary>
public class CreateAssetTransactionHandler : ICommandHandler<CreateAssetTransactionCommand, GenericCommandResult<AssetTransaction>>
{
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAssetTransactionHandler"/> class.
    /// </summary>
    /// <param name="unitOfWork">The unit of work for repository access.</param>
    public CreateAssetTransactionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Handles the create asset transaction command asynchronously.
    /// </summary>
    /// <param name="command">The command containing transaction details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result containing the created transaction or error message.</returns>
    public async Task<GenericCommandResult<AssetTransaction>> HandleAsync(
        CreateAssetTransactionCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Fail Fast: Apply business rule validations
            // (Data Annotations are already validated by ASP.NET Core framework)

            // Create the entity using the factory method (which validates internally)
            var transaction = AssetTransaction.Create(
                ticker: command.Ticker,
                quantity: command.Quantity,
                price: command.Price,
                operationSide: command.OperationSide,
                custody: command.Custody);

            // Persist the transaction
            var createdTransaction = await _unitOfWork.AssetTransactions.CreateAsync(transaction, cancellationToken);

            // Save changes to database
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new GenericCommandResult<AssetTransaction>(
                success: true,
                message: $"Asset transaction created successfully. Id: {createdTransaction.Id}",
                data: createdTransaction);
        }
        catch (ArgumentException ex)
        {
            return new GenericCommandResult<AssetTransaction>(
                success: false,
                message: $"Validation error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new GenericCommandResult<AssetTransaction>(
                success: false,
                message: $"An unexpected error occurred: {ex.Message}");
        }
    }
}
