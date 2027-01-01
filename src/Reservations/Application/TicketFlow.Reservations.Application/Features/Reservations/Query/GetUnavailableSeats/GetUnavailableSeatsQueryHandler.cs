using FluentValidation;
using TicketFlow.Reservations.Application.Readers;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;

public sealed class GetUnavailableSeatsQueryHandler(IReservationReader reader, IValidator<GetUnavailableSeatsQuery> validator)
{
    public async Task<Result<List<GetUnavailableSeatsQueryDTO>>> HandleAsync(GetUnavailableSeatsQuery query, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            return Result<List<GetUnavailableSeatsQueryDTO>>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var result = await reader.GetUnavailableSeatsAsync(query.EventId, ct);

        return result;
    }
}
