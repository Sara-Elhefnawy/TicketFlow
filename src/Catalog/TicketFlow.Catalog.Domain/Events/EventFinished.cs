using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Catalog.Domain.Events;

public sealed record EventFinished(Guid EventId, Guid VenueId) : DomainEvent;
