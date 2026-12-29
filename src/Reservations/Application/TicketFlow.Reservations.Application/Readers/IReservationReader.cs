using TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;

namespace TicketFlow.Reservations.Application.Readers;

public interface IReservationReader
{
    Task<List<GetUnavailableSeatsQueryDTO>> GetUnavailableSeatsAsync(Guid eventId, CancellationToken ct);
}
