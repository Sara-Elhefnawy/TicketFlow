using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Readers;

public interface IEventReader
{
    Task<PagedResult<GetAllEventsQueryDTO>> GetAllEventsAsync(GetAllEventsQuery query, CancellationToken ct = default);
    Task<GetAllEventsQueryDTO?> GetEventByIdAsync(Guid id, CancellationToken ct = default);
}
