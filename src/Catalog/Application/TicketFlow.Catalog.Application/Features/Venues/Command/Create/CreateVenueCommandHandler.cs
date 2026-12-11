using TicketFlow.Catalog.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Venues.Command.Create;

public sealed class CreateVenueCommandHandler(ICatalogDbContext dbContext)
{
    public async Task<Result<Guid>> Handle(CreateVenueCommand request, CancellationToken ct)
    {
        var venue = Venue.Create(request.Name, request.City, request.Address);
        if (venue.IsFailure)
            return venue.Error!;

        dbContext.Venues.Add(venue.Value);
        await dbContext.SaveChangesAsync(ct);

        return Result<Guid>.Created(venue.Value.Id);
    }
}
