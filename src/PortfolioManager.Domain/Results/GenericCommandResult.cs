namespace PortfolioManager.Domain.Results;

/// <summary>
/// Generic command result pattern for standardized operation responses.
/// </summary>
/// <typeparam name="T">The type of data returned by the command.</typeparam>
public class GenericCommandResult<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenericCommandResult{T}"/> class.
    /// </summary>
    /// <param name="success">Indicates whether the operation was successful.</param>
    /// <param name="message">A message describing the operation result.</param>
    /// <param name="data">The data returned by the operation.</param>
    public GenericCommandResult(bool success, string message, T? data = default)
    {
        Success = success;
        Message = message;
        Data = data;
    }

    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// </summary>
    public bool Success { get; private set; }

    /// <summary>
    /// Gets the result message (success or error description).
    /// </summary>
    public string Message { get; private set; }

    /// <summary>
    /// Gets the returned data, if any.
    /// </summary>
    public T? Data { get; private set; }
}
