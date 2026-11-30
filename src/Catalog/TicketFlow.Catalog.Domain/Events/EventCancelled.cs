using TicketFlow.SharedKernel;

namespace TicketFlow.Catalog.Domain.Events;

public sealed record EventCancelled(Guid EventId, Guid VenueId) : DomainEvent;
