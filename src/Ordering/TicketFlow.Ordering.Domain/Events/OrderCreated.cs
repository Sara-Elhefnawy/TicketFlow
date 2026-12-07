using TicketFlow.SharedKernel.DomainEvents;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Ordering.Domain.Events;

public sealed record OrderCreated(Guid OrderId, Guid ReservationId, Money Total) : DomainEvent;
