using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Catalog.Domain.Events;

public sealed record EventCancelled(Guid EventId, Guid VenueId) : DomainEvent;
