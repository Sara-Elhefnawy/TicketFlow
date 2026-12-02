using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketFlow.Reservations.Infrastructure.Persistence;

public sealed class ReservationsDbContextFactory : IDesignTimeDbContextFactory<ReservationsDbContext>
{
    public ReservationsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        var optionsBuilder = new DbContextOptionsBuilder<ReservationsDbContext>();

        optionsBuilder.UseNpgsql(connectionString,
            npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", ReservationsDbContext.Schema));

        return new ReservationsDbContext(optionsBuilder.Options);
    }
}
