using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Catalog.Domain.Events;

public sealed record EventPublished(Guid EventId, Guid VenueId) : DomainEvent;
