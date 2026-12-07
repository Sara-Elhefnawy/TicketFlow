using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Reservations.Domain.Events;

// The user paid in time, so the seats are now truly theirs.
public sealed record ReservationCompleted(Guid ReservationId, Guid ConcertId, IReadOnlyList<Guid> SeatIds)
    : DomainEvent;
