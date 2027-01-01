using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Venues.Create;

public sealed class CreateVenueEndpoint(ICatalogDbContext dbContext, IValidator<CreateVenueCommand> validator) : Endpoint<CreateVenueRequest, Guid>
{
    public override void Configure()
    {
        Post("/api/venues");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateVenueRequest request, CancellationToken ct)
    {
        var handler = new CreateVenueCommandHandler(dbContext, validator);

        var result = await handler.Handle(new CreateVenueCommand(request.Name, request.City, request.Address), ct);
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
