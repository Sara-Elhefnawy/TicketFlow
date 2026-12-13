using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using TicketFlow.Reservations.Infrastructure.Persistence;
using Xunit;

namespace TicketFlow.Reservations.IntegrationTests;

public sealed class ReservationsDatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    public ReservationsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ReservationsDbContext>()
            .UseNpgsql(_postgres.GetConnectionString(),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", ReservationsDbContext.Schema))
            .Options;

        return new ReservationsDbContext(options);
    }
}
