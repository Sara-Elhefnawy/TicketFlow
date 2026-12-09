using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Domain;

namespace TicketFlow.Ordering.Application;

public interface IOrderingDbContext
{
    DbSet<Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
