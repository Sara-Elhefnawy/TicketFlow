using FastEndpoints;
using FluentValidation;
using TicketFlow.Reservations.Application;
using TicketFlow.Reservations.Application.Features.Reservations.Commands.Complete;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Reservations.Reservations.Complete;

public sealed class CompleteReservationEndpoint(
    IReservationDbContext dbContext,
    IHostEnvironment environment,
    IValidator<CompleteReservationCommand> validator) : Endpoint<CompleteReservationRequest>
{
    public override void Configure()
    {
        Post("/api/reservations/{ReservationId}/complete");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CompleteReservationRequest request, CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        var handler = new CompleteReservationCommandHandler(dbContext, validator);

        var result = await handler.Handle(new CompleteReservationCommand(request.ReservationId), ct);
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

        await Send.NoContentAsync(ct);
    }
}
