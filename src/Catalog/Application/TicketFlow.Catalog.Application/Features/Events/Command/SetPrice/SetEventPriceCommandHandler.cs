using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;

public sealed class SetEventPriceCommandHandler(ICatalogDbContext dbContext)
{
    public async Task<Result> Handle(SetEventPriceCommand request, CancellationToken ct)
    {
        var eventEntity = await dbContext.Events.FirstOrDefaultAsync(e => e.Id == request.EventId, ct);
        if (eventEntity is null)
            return EventErrors.NotFound;

        var result = eventEntity.SetPrice(request.Section, new Money(request.Amount, request.Currency));
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);
        return result;
    }
}
