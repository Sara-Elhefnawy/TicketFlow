using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Reservations.Reservations.GetUnavailableSeats;

public sealed record GetUnavailableSeatsRequest(
    [property: QueryParam] Guid EventId);
