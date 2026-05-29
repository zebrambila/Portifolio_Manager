using Microsoft.AspNetCore.Mvc;
using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Api.Controllers;

/// <summary>
/// API controller for managing asset transactions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AssetTransactionsController : ControllerBase
{
    private readonly CreateAssetTransactionHandler _createHandler;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetTransactionsController"/> class.
    /// </summary>
    /// <param name="createHandler">Handler for creating asset transactions.</param>
    /// <param name="unitOfWork">Unit of work for repository access.</param>
    public AssetTransactionsController(
        CreateAssetTransactionHandler createHandler,
        IUnitOfWork unitOfWork)
    {
        _createHandler = createHandler;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Creates a new asset transaction.
    /// </summary>
    /// <param name="command">The command containing transaction details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the operation with the created transaction.</returns>
    /// <response code="200">Transaction created successfully.</response>
    /// <response code="400">Validation error or business rule violation.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateAssetTransactionCommand command,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _createHandler.HandleAsync(command, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }

    /// <summary>
    /// Retrieves all asset transactions.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of all asset transactions.</returns>
    /// <response code="200">List of transactions retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            var transactions = await _unitOfWork.AssetTransactions.GetAllAsync(cancellationToken);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves a specific asset transaction by ID.
    /// </summary>
    /// <param name="id">The transaction ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested transaction.</returns>
    /// <response code="200">Transaction retrieved successfully.</response>
    /// <response code="404">Transaction not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var transaction = await _unitOfWork.AssetTransactions.GetByIdAsync(id, cancellationToken);
            if (transaction == null)
            {
                return NotFound(new { message = $"Transaction with ID {id} not found." });
            }

            return Ok(transaction);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all asset transactions for a specific ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of transactions for the ticker.</returns>
    /// <response code="200">Transactions retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("ticker/{ticker}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByTickerAsync(string ticker, CancellationToken cancellationToken)
    {
        try
        {
            var transactions = await _unitOfWork.AssetTransactions.GetByTickerAsync(ticker, cancellationToken);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }
}
