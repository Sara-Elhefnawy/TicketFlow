using FastEndpoints;
using FluentValidation;
using TicketFlow.Api.Endpoints;
using TicketFlow.Reservations.Application;
using TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Reservations.Reservations.Hold;

public sealed class HoldReservationEndpoint(IReservationDbContext dbContext, IValidator<HoldReservationCommand> validator) : Endpoint<HoldReservationRequest, Guid>
{
    public override void Configure()
    {
        Post("/api/reservations");
        AllowAnonymous();
    }

    public override async Task HandleAsync(HoldReservationRequest request, CancellationToken ct)
    {
        var handler = new HoldReservationCommandHandler(dbContext, validator);

        var result = await handler.HandleAsync(new HoldReservationCommand(
            ApiTestUsers.DefaultUserId,
            request.EventId,
            request.SeatIds), ct);
        if (result.IsFailure)
        {
            var status = result.Error!.Type switch
            {
                ErrorType.NotFound => 404,
                ErrorType.Conflict => 409,
                _ => 400
            };
            AddError(result.Error.Message);
            await Send.ErrorsAsync(status, ct);
            return;
        }

        await Send.ResponseAsync(result.Value, 201, ct);
    }
}
