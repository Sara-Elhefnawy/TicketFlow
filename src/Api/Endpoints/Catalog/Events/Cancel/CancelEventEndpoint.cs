using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Command.Cancel;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.Cancel;

public sealed class CancelEventEndpoint(ICatalogDbContext dbContext, IValidator<CancelEventCommand> validator) : Endpoint<CancelEventRequest>
{
    public override void Configure()
    {
        Post("/api/events/{EventId}/cancel");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancelEventRequest request, CancellationToken ct)
    {
        var handler = new CancelEventCommandHandler(dbContext, validator);

        var result = await handler.Handle(new CancelEventCommand(request.EventId), ct);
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
