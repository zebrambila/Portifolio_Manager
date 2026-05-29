using Microsoft.AspNetCore.Mvc;
using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Api.Controllers;

/// <summary>
/// API controller for managing dividend records.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DividendsController : ControllerBase
{
    private readonly CreateDividendHandler _createHandler;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="DividendsController"/> class.
    /// </summary>
    /// <param name="createHandler">Handler for creating dividends.</param>
    /// <param name="unitOfWork">Unit of work for repository access.</param>
    public DividendsController(
        CreateDividendHandler createHandler,
        IUnitOfWork unitOfWork)
    {
        _createHandler = createHandler;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Creates a new dividend record.
    /// </summary>
    /// <param name="command">The command containing dividend details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the operation with the created dividend.</returns>
    /// <response code="200">Dividend created successfully.</response>
    /// <response code="400">Validation error or business rule violation (e.g., ticker has no BUY transactions).</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateDividendCommand command,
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
    /// Retrieves all dividend records.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of all dividends.</returns>
    /// <response code="200">List of dividends retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            var dividends = await _unitOfWork.Dividends.GetAllAsync(cancellationToken);
            return Ok(dividends);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves a specific dividend record by ID.
    /// </summary>
    /// <param name="id">The dividend ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested dividend.</returns>
    /// <response code="200">Dividend retrieved successfully.</response>
    /// <response code="404">Dividend not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var dividend = await _unitOfWork.Dividends.GetByIdAsync(id, cancellationToken);
            if (dividend == null)
            {
                return NotFound(new { message = $"Dividend with ID {id} not found." });
            }

            return Ok(dividend);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all dividend records for a specific ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of dividends for the ticker.</returns>
    /// <response code="200">Dividends retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("ticker/{ticker}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByTickerAsync(string ticker, CancellationToken cancellationToken)
    {
        try
        {
            var dividends = await _unitOfWork.Dividends.GetByTickerAsync(ticker, cancellationToken);
            return Ok(dividends);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gets the total dividend value for a specific ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total dividend value for the ticker.</returns>
    /// <response code="200">Total dividend retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("ticker/{ticker}/total")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTotalByTickerAsync(string ticker, CancellationToken cancellationToken)
    {
        try
        {
            var total = await _unitOfWork.Dividends.GetTotalDividendByTickerAsync(ticker, cancellationToken);
            return Ok(new { ticker = ticker.ToUpperInvariant(), totalDividend = total });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }
}
