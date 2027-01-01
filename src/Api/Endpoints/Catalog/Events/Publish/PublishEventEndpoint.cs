using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Command.Publish;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.Publish;

public sealed class PublishEventEndpoint(ICatalogDbContext dbContext, IValidator<PublishEventCommand> validator) : Endpoint<PublishEventRequest>
{
    public override void Configure()
    {
        Post("/api/events/{EventId}/publish");
        AllowAnonymous();
    }

    public override async Task HandleAsync(PublishEventRequest request, CancellationToken ct)
    {
        var handler = new PublishEventCommandHandler(dbContext, validator);

        var result = await handler.Handle(new PublishEventCommand(request.EventId), ct);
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
