using FluentValidation;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetAll;

public sealed class GetAllEventsQueryHandler(IEventReader reader, IValidator<GetAllEventsQuery> validator)
{
    public async Task<Result<PagedResult<GetAllEventsQueryDTO>>> HandleAsync(GetAllEventsQuery query,
        CancellationToken ct = default)
    {
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            return Result<PagedResult<GetAllEventsQueryDTO>>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var events = await reader.GetAllEventsAsync(query, ct);

        return events;
    }
}
