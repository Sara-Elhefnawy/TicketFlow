using Microsoft.EntityFrameworkCore.Diagnostics;
using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.SharedKernel.Infrastructure.Interceptors;

public class SavedChangesInterceptor(IDomainEventDispatcher dispatcher) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result,
        CancellationToken ct = default)
    {
        if (eventData.Context is null) return result;

        var entities = eventData.Context.ChangeTracker.Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count != 0).Select(e => e.Entity).ToList();

        await base.SavedChangesAsync(eventData, result, ct);

        foreach (var entity in entities)
            await entity.DispatchEventsAsync(dispatcher, ct);

        return result;
    }
}
