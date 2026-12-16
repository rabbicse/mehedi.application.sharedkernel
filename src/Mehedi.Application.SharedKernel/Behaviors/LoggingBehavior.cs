using System.Diagnostics;
using Mehedi.Application.SharedKernel.Extensions;
using Mehedi.Mediator;
using Microsoft.Extensions.Logging;

namespace Mehedi.Application.SharedKernel.Behaviors;

/// <summary>
/// Pipeline behavior that logs each request handled through the mediator and how long it took.
/// Register it with <c>options.AddOpenBehavior(typeof(LoggingBehavior&lt;,&gt;))</c>.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="logger">The logger to write to.</param>
public partial class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger = logger;

    /// <summary>
    /// Logs the request name, runs the rest of the pipeline, then logs the time taken.
    /// </summary>
    /// <param name="request">The request being handled.</param>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The response from the rest of the pipeline.</returns>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        if (!_logger.IsEnabled(LogLevel.Information))
        {
            return await next().ConfigureAwait(false);
        }

        var commandName = request.GetGenericTypeName();
        LogHandling(commandName);

        var started = Stopwatch.GetTimestamp();
        var response = await next().ConfigureAwait(false);

        var timeTaken = Stopwatch.GetElapsedTime(started).TotalSeconds;
        LogHandled(commandName, timeTaken);

        return response;
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Handling command '{CommandName}'")]
    private partial void LogHandling(string commandName);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Command '{CommandName}' handled ({TimeTaken} seconds)")]
    private partial void LogHandled(string commandName, double timeTaken);
}
