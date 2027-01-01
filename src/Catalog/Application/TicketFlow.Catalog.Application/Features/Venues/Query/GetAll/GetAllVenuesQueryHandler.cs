using FluentValidation;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;

public sealed class GetAllVenuesQueryHandler(IVenueReader reader, IValidator<GetAllVenuesQuery> validator)
{
    public async Task<Result<PagedResult<GetAllVenuesQueryDTO>>> HandleAsync(GetAllVenuesQuery query, CancellationToken ct = default)
    {
        var validation = await validator.ValidateAsync(query, ct);
        if (!validation.IsValid)
            return Result<PagedResult<GetAllVenuesQueryDTO>>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var venues = await reader.GetAllVenuesAsync(query, ct);

        return venues;
    }
}
