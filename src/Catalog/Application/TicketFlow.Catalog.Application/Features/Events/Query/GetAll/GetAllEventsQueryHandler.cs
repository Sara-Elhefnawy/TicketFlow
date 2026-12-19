using TicketFlow.Catalog.Application.Abstractions;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetAll;

public sealed class GetAllEventsQueryHandler(IEventReader reader)
{
    public async Task<Result<PagedResult<GetAllEventsQueryDTO>>> HandleAsync(GetAllEventsQuery query,
        CancellationToken ct = default)
    {
        var events = await reader.GetAllEventsAsync(query, ct);

        return events;
    }
}
