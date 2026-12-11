namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;

public sealed record HoldReservationCommand(
    Guid UserId,
    Guid EventId,
    IReadOnlyCollection<Guid> SeatIds);
