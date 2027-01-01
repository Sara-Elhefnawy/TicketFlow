using FluentValidation;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetById;

public sealed class GetEventByIdQueryHandler(IEventReader reader, IValidator<GetEventByIdQuery> validator)
{
    public async Task<Result<GetAllEventsQueryDTO?>> Handle(GetEventByIdQuery query, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            return Result<GetAllEventsQueryDTO?>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var events = await reader.GetEventByIdAsync(query.Id, ct);

        return events is null ? EventErrors.NotFound : events;
    }
}
