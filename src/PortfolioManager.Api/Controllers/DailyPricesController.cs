using Microsoft.AspNetCore.Mvc;
using PortfolioManager.Domain.Commands;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Domain.Repositories;

namespace PortfolioManager.Api.Controllers;

/// <summary>
/// API controller for managing daily price records.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DailyPricesController : ControllerBase
{
    private readonly CreateDailyPriceHandler _createHandler;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Initializes a new instance of the <see cref="DailyPricesController"/> class.
    /// </summary>
    /// <param name="createHandler">Handler for creating daily prices.</param>
    /// <param name="unitOfWork">Unit of work for repository access.</param>
    public DailyPricesController(
        CreateDailyPriceHandler createHandler,
        IUnitOfWork unitOfWork)
    {
        _createHandler = createHandler;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Creates a new daily price record.
    /// </summary>
    /// <param name="command">The command containing daily price details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the operation with the created daily price.</returns>
    /// <response code="200">Daily price created successfully.</response>
    /// <response code="400">Validation error or business rule violation (e.g., duplicate price, ticker not found).</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateDailyPriceCommand command,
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
    /// Retrieves all daily price records.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of all daily prices.</returns>
    /// <response code="200">List of daily prices retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            var prices = await _unitOfWork.DailyPrices.GetAllAsync(cancellationToken);
            return Ok(prices);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves a specific daily price record by ID.
    /// </summary>
    /// <param name="id">The daily price ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested daily price.</returns>
    /// <response code="200">Daily price retrieved successfully.</response>
    /// <response code="404">Daily price not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var price = await _unitOfWork.DailyPrices.GetByIdAsync(id, cancellationToken);
            if (price == null)
            {
                return NotFound(new { message = $"Daily price with ID {id} not found." });
            }

            return Ok(price);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all daily price records for a specific ticker.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of daily prices for the ticker, ordered by date (ascending).</returns>
    /// <response code="200">Daily prices retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("ticker/{ticker}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByTickerAsync(string ticker, CancellationToken cancellationToken)
    {
        try
        {
            var prices = await _unitOfWork.DailyPrices.GetByTickerAsync(ticker, cancellationToken);
            return Ok(prices);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves daily prices for a specific ticker within a date range.
    /// </summary>
    /// <param name="ticker">The ticker symbol.</param>
    /// <param name="startDate">The start date (ISO 8601 format: yyyy-MM-dd).</param>
    /// <param name="endDate">The end date (ISO 8601 format: yyyy-MM-dd).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of daily prices within the date range, ordered by date (ascending).</returns>
    /// <response code="200">Daily prices retrieved successfully.</response>
    /// <response code="400">Invalid date format.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("ticker/{ticker}/range")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByTickerAndDateRangeAsync(
        string ticker,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken)
    {
        try
        {
            if (startDate > endDate)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date." });
            }

            var prices = await _unitOfWork.DailyPrices.GetByTickerAndDateRangeAsync(
                ticker,
                startDate,
                endDate,
                cancellationToken);

            return Ok(prices);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }
}
