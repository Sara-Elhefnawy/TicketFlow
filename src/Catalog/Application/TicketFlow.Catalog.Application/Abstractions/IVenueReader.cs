using TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Abstractions;

public interface IVenueReader
{
    Task<PagedResult<GetAllVenuesQueryDTO>> GetAllVenuesAsync(GetAllVenuesQuery query, CancellationToken ct = default);
}
