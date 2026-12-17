using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.SharedKernel;

public interface IAggregateRoot
{
    IReadOnlyList<DomainEvent> DomainEvents { get; }

    // Public on purpose: after the infrastructure has dispatched the events, it clears them so they are never sent twice.
    void ClearDomainEvents();
}
