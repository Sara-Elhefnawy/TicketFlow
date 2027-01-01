using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;
using TicketFlow.Catalog.Application.Readers;

namespace TicketFlow.Api.Endpoints.Catalog.Venues.GetAll;

public sealed class ListVenuesEndpoint(IVenueReader reader, IValidator<GetAllVenuesQuery> validator) : Endpoint<ListVenuesRequest>
{
    public override void Configure()
    {
        Get("/api/venues");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ListVenuesRequest request, CancellationToken ct)
    {
        var query = new GetAllVenuesQuery(request.PageNumber, request.PageSize, request.Name, request.City,
            request.Address);

        var handler = new GetAllVenuesQueryHandler(reader, validator);
        var result = await handler.HandleAsync(query, ct);
        if (result.IsFailure)
        {
            AddError(result.Error!.Message);
            await Send.ErrorsAsync(400, ct);
            return;
        }

        await Send.OkAsync(result.Value, ct);
    }
}
