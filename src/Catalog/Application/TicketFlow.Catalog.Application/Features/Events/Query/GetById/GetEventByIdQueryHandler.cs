using TicketFlow.Catalog.Application.Abstractions;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetById;

public sealed class GetEventByIdQueryHandler(IEventReader reader)
{
    public async Task<Result<GetAllEventsQueryDTO?>> HandleAsync(GetEventByIdQuery query, CancellationToken ct)
    {
        var events = await reader.GetEventByIdAsync(query.Id, ct);

        return events is null ? EventErrors.NotFound : events;
    }
}
