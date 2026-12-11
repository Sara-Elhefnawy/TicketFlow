using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Application;

public interface ICatalogDbContext
{
    DbSet<Venue> Venues { get; }
    DbSet<Event> Events { get; }
    DbSet<Seat> Seats { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
