using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.SetPrice;

public sealed class SetEventPriceEndpoint(ICatalogDbContext dbContext, IValidator<SetEventPriceCommand> validator) : Endpoint<SetEventPriceRequest>
{
    public override void Configure()
    {
        Post("/api/events/{EventId}/prices");
        AllowAnonymous();
    }

    public override async Task HandleAsync(SetEventPriceRequest req, CancellationToken ct)
    {
        var query = new SetEventPriceCommand(req.EventId, req.Section, req.Amount, req.Currency);

        var handler = new SetEventPriceCommandHandler(dbContext, validator);

        var result = await handler.Handle(query, ct);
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
