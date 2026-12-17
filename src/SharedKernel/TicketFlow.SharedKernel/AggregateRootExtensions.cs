using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.SharedKernel;

public static class AggregateRootExtensions
{
    // DispatchEventsAsync doesn't know how to deliver (log it, call a handler, send to RabbitMQ).
    // It only knows the process: take notes, give them to the deliverer, then empty the box.
    public static async Task DispatchEventsAsync(
        this IAggregateRoot aggregateRoot,
        IDomainEventDispatcher dispatcher,
        CancellationToken ct = default)
    {
        // copy the list that lives in memory, inside the aggregate object
        var events = aggregateRoot.DomainEvents.ToList();
        if (events.Count == 0) return;

        // hand the copied list to the dispatcher
        await dispatcher.DispatchAsync(events, ct);

        // Clear ONLY AFTER dispatch succeeded.
        aggregateRoot.ClearDomainEvents();
    }
}
