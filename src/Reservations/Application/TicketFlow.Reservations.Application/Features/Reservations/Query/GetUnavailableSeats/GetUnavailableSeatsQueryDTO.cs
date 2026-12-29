namespace TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;

public sealed record GetUnavailableSeatsQueryDTO(
    Guid EventId,
    Guid SeatId);
