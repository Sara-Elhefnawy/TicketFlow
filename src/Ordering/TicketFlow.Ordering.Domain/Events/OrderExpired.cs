using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Ordering.Domain.Events;

public sealed record OrderExpired(Guid OrderId, Guid ReservationId) : DomainEvent;
