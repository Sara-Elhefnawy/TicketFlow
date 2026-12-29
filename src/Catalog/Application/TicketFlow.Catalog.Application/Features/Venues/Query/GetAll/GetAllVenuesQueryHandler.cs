using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;

public sealed class GetAllVenuesQueryHandler(IVenueReader reader)
{
    public async Task<Result<PagedResult<GetAllVenuesQueryDTO>>> HandleAsync(GetAllVenuesQuery query, CancellationToken ct = default)
    {
        var venues = await reader.GetAllVenuesAsync(query, ct);

        return venues;
    }
}
