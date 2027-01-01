using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Command.Finish;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.Finish;

public sealed class FinishEventEndpoint(ICatalogDbContext dbContext, IValidator<FinishEventCommand> validator) : Endpoint<FinishEventRequest>
{
    public override void Configure()
    {
        Post("/api/events/{EventId}/finish");
        AllowAnonymous();
    }

    public override async Task HandleAsync(FinishEventRequest request, CancellationToken ct)
    {
        var handler = new FinishEventCommandHandler(dbContext, validator);

        var result = await handler.Handle(new FinishEventCommand(request.EventId), ct);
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
