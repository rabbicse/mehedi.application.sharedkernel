using Mehedi.Application.SharedKernel.Behaviors;
using Mehedi.Mediator;
using Microsoft.Extensions.Logging;

namespace Mehedi.Application.SharedKernel.UnitTests;

public class LoggingBehaviorTests
{
    private sealed record Ping : IRequest<string>;

    private sealed class CapturingLogger<T>(LogLevel minimum) : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= minimum;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Messages.Add(formatter(state, exception));
    }

    [Fact]
    public async Task Logs_before_and_after_the_handler_and_returns_its_response()
    {
        var logger = new CapturingLogger<LoggingBehavior<Ping, string>>(LogLevel.Information);
        var behavior = new LoggingBehavior<Ping, string>(logger);

        var response = await behavior.Handle(new Ping(), () => Task.FromResult("pong"), CancellationToken.None);

        Assert.Equal("pong", response);
        Assert.Equal(2, logger.Messages.Count);
        Assert.Equal("Handling command 'Ping'", logger.Messages[0]);
        Assert.StartsWith("Command 'Ping' handled (", logger.Messages[1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Skips_logging_when_information_is_disabled()
    {
        var logger = new CapturingLogger<LoggingBehavior<Ping, string>>(LogLevel.Warning);
        var behavior = new LoggingBehavior<Ping, string>(logger);

        var response = await behavior.Handle(new Ping(), () => Task.FromResult("pong"), CancellationToken.None);

        Assert.Equal("pong", response);
        Assert.Empty(logger.Messages);
    }
}
