using Microsoft.EntityFrameworkCore;
using Npgsql;
using TicketFlow.Reservations.Application;
using TicketFlow.Reservations.Application.Exceptions;
using TicketFlow.Reservations.Domain;
using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Reservations.Infrastructure.Persistence;

public sealed class ReservationsDbContext(DbContextOptions<ReservationsDbContext> options) : DbContext(options), IReservationDbContext
{
    public const string Schema = "reservations";

    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Ignore<DomainEvent>();

        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationsDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await base.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                                           {
                                               SqlState: PostgresErrorCodes.UniqueViolation,
                                               ConstraintName: "ux_reservation_seats_event_seat_active"
                                           })
        {

            throw new SeatAlreadyTakenException();
        }
    }
}
