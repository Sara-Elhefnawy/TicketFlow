using FluentValidation;
using TicketFlow.Catalog.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Application.Features.Venues.Command.Create;

public sealed class CreateVenueCommandHandler(ICatalogDbContext dbContext, IValidator<CreateVenueCommand> validator)
{
    public async Task<Result<Guid>> Handle(CreateVenueCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<Guid>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var venue = Venue.Create(request.Name, request.City, request.Address);
        if (venue.IsFailure)
            return venue.Error!;

        dbContext.Venues.Add(venue.Value);
        await dbContext.SaveChangesAsync(ct);

        return Result<Guid>.Created(venue.Value.Id);
    }
}
