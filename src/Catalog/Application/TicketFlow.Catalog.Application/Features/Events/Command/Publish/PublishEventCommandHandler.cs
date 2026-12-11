using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Publish;

public sealed class PublishEventCommandHandler(ICatalogDbContext dbContext)
{
    public async Task<Result> Handle(PublishEventCommand request, CancellationToken ct)
    {
        var eventEntity = await dbContext.Events.FirstOrDefaultAsync(e => e.Id == request.EventId, ct);
        if (eventEntity is null)
            return EventErrors.NotFound;

        var result = eventEntity.Publish(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);
        return result;
    }
}
