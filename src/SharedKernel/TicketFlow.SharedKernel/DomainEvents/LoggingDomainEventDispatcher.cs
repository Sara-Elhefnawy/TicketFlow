using Microsoft.Extensions.Logging;

namespace TicketFlow.SharedKernel.DomainEvents;

public class LoggingDomainEventDispatcher(ILogger<LoggingDomainEventDispatcher>? logger = null) : IDomainEventDispatcher
{
    public async Task DispatchAsync(IReadOnlyList<DomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            if (logger is not null)
                logger.LogInformation("Dispatching domain event: {DomainEvent}", domainEvent.GetType().Name);
            await Task.Delay(10, ct); // Simulate some asynchronous work
        }
    }
}
