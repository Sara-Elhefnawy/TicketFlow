using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;

public sealed class GetEventSeatLayoutQueryHandler(ISeatReader reader)
{
    public async Task<Result<GetEventSeatLayoutQueryDTO?>> HandleAsync(
        GetEventSeatLayoutQuery query,
        CancellationToken ct = default)
    {
        var layout = await reader.GetEventSeatLayoutAsync(query.EventId, ct);

        return layout is null ? EventErrors.NotFound : layout;
    }
}
