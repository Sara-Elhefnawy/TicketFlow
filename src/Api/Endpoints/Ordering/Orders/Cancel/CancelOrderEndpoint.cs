using FastEndpoints;
using FluentValidation;
using TicketFlow.Ordering.Application;
using TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Ordering.Orders.Cancel;

public sealed class CancelOrderEndpoint(IOrderingDbContext dbContext, IValidator<CancelOrderCommand> validator) : Endpoint<CancelOrderRequest>
{
    public override void Configure()
    {
        Post("/api/orders/{OrderId}/cancel");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancelOrderRequest request, CancellationToken ct)
    {
        var handler = new CancelOrderCommandHandler(dbContext, validator);

        var result = await handler.Handle(new CancelOrderCommand(request.OrderId), ct);
        if (result.IsFailure)
        {
            var status = result.Error!.Type == ErrorType.NotFound ? 404 : 400;
            AddError(result.Error.Message);
            await Send.ErrorsAsync(status, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
