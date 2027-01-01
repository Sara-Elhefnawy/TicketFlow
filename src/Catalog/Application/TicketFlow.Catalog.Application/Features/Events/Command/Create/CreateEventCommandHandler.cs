using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Create;

public sealed class CreateEventCommandHandler(ICatalogDbContext dbContext, IValidator<CreateEventCommand> validator)
{
    public async Task<Result<Guid>> Handle(CreateEventCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<Guid>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        if (!await dbContext.Venues.AnyAsync(v => v.Id == request.VenueId, ct))
            return VenueErrors.NotFound;

        var eventResult = Event.Create(
            request.Title,
            request.Description,
            request.VenueId,
            request.StartsAtUtc,
            DateTime.UtcNow);
        if (eventResult.IsFailure)
            return eventResult.Error!;

        dbContext.Events.Add(eventResult.Value);
        await dbContext.SaveChangesAsync(ct);

        return Result<Guid>.Created(eventResult.Value.Id);
    }
}
