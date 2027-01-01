namespace TicketFlow.Api.Endpoints.Reservations.Reservations.Hold;

public sealed record HoldReservationRequest(Guid EventId, IReadOnlyCollection<Guid> SeatIds);
