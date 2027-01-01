using FluentValidation;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;

public sealed class GetEventSeatLayoutQueryHandler(ISeatReader reader, IValidator<GetEventSeatLayoutQuery> validator)
{
    public async Task<Result<GetEventSeatLayoutQueryDTO?>> HandleAsync(
        GetEventSeatLayoutQuery query,
        CancellationToken ct = default)
    {
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            return Result<GetEventSeatLayoutQueryDTO?>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var layout = await reader.GetEventSeatLayoutAsync(query.EventId, ct);

        return layout is null ? EventErrors.NotFound : layout;
    }
}
