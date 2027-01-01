using FastEndpoints;
using FluentValidation;
using TicketFlow.Ordering.Application;
using TicketFlow.Ordering.Application.Abstractions;
using TicketFlow.Ordering.Application.Features.Orders.Command.Create;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Ordering.Orders.Create;

public sealed class CreateOrderEndpoint(
    IOrderingDbContext dbContext,
    IReservationLookup reservations,
    IValidator<CreateOrderCommand> validator) : Endpoint<CreateOrderRequest, Guid>
{
    public override void Configure()
    {
        Post("/api/orders");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var handler = new CreateOrderCommandHandler(dbContext, reservations, validator);

        var result = await handler.Handle(new CreateOrderCommand(request.ReservationId), ct);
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
