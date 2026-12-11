using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Domain;

namespace TicketFlow.Reservations.Application;

public interface IReservationDbContext
{
    DbSet<Reservation> Reservations { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
