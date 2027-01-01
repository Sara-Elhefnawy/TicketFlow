using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Command.Create;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.Create;

public sealed class CreateEventEndpoint(ICatalogDbContext dbContext, IValidator<CreateEventCommand> validator) : Endpoint<CreateEventRequest, Guid>
{
    public override void Configure()
    {
        Post("/api/events");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateEventRequest request, CancellationToken ct)
    {
        var command = new CreateEventCommand(request.Title, request.Description, request.VenueId, request.StartsAtUtc);

        var handler = new CreateEventCommandHandler(dbContext, validator);

        var result = await handler.Handle(command, ct);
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
