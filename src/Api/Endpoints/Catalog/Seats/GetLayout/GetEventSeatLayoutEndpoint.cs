using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Seats.GetLayout;

public sealed class GetEventSeatLayoutEndpoint(ISeatReader reader, IValidator<GetEventSeatLayoutQuery> validator) : Endpoint<GetEventSeatLayoutRequest, GetEventSeatLayoutQueryDTO>
{
    public override void Configure()
    {
        Get("/api/events/{EventId}/seats");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetEventSeatLayoutRequest request, CancellationToken ct)
    {
        var handler = new GetEventSeatLayoutQueryHandler(reader, validator);

        var result = await handler.HandleAsync(new GetEventSeatLayoutQuery(request.EventId), ct);
        if (result.IsFailure)
        {
            var status = result.Error!.Type == ErrorType.NotFound ? 404 : 400;
            AddError(result.Error.Message);
            await Send.ErrorsAsync(status, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
