using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Seats.Command.Create;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Seats.Create;

public sealed class CreateSeatEndpoint(ICatalogDbContext dbContext, IValidator<CreateSeatCommand> validator) : Endpoint<CreateSeatRequest, Guid>
{
    public override void Configure()
    {
        Post("/api/seats");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateSeatRequest request, CancellationToken ct)
    {
        var handler = new CreateSeatCommandHandler(dbContext, validator);

        var result = await handler.Handle(new CreateSeatCommand(request.VenueId, request.Row, request.Number, request.Section), ct);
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
