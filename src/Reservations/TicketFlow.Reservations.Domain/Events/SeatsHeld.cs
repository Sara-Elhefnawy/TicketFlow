using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Reservations.Domain.Events;

public sealed record SeatsHeld(
    Guid ReservationId,
    Guid ConcertId,
    Guid UserId,
    IReadOnlyList<Guid> SeatIds,
    DateTime ExpiresAtUtc) : DomainEvent;
