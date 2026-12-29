using TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;

namespace TicketFlow.Catalog.Application.Readers;

public interface ISeatReader
{
    Task<GetEventSeatLayoutQueryDTO?> GetEventSeatLayoutAsync(Guid eventId, CancellationToken ct = default);
}
