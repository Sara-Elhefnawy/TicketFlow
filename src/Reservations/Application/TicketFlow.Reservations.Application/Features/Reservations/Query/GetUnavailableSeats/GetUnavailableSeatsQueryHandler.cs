using TicketFlow.Reservations.Application.Readers;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;

public sealed class GetUnavailableSeatsQueryHandler(IReservationReader reader)
{
    public async Task<Result<List<GetUnavailableSeatsQueryDTO>>> HandleAsync(GetUnavailableSeatsQuery query, CancellationToken ct)
    {
        var result = await reader.GetUnavailableSeatsAsync(query.EventId, ct);

        return result;
    }
}
