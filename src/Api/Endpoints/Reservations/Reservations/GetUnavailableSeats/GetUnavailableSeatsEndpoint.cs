using FastEndpoints;
using FluentValidation;
using TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;
using TicketFlow.Reservations.Application.Readers;

namespace TicketFlow.Api.Endpoints.Reservations.Reservations.GetUnavailableSeats;

public sealed class GetUnavailableSeatsEndpoint(IReservationReader reader, IValidator<GetUnavailableSeatsQuery> validator) : Endpoint<GetUnavailableSeatsRequest, List<GetUnavailableSeatsQueryDTO>>
{
    public override void Configure()
    {
        Get("/api/events/{EventId}/unavailable-seats");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetUnavailableSeatsRequest request, CancellationToken ct)
    {
        var handler = new GetUnavailableSeatsQueryHandler(reader, validator);

        var result = await handler.HandleAsync(new GetUnavailableSeatsQuery(request.EventId), ct);
        if (result.IsFailure)
        {
            AddError(result.Error!.Message);
            await Send.ErrorsAsync(400, ct);
            return;
        }

        await Send.OkAsync(result.Value, ct);
    }
}
