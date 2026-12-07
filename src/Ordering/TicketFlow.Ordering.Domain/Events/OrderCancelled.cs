using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Ordering.Domain.Events;

public sealed record OrderCancelled(Guid OrderId, Guid ReservationId) : DomainEvent;
