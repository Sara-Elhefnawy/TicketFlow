using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TicketFlow.Reservations.Infrastructure.Persistence;

public sealed class ReservationsDbContextFactory : IDesignTimeDbContextFactory<ReservationsDbContext>
{
    public ReservationsDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddUserSecrets("6b2b130d-b22e-441c-8710-c878817e11b4")
            .AddEnvironmentVariables().Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing.");

        var optionsBuilder = new DbContextOptionsBuilder<ReservationsDbContext>();

        optionsBuilder.UseNpgsql(connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", ReservationsDbContext.Schema));

        return new ReservationsDbContext(optionsBuilder.Options);
    }
}
