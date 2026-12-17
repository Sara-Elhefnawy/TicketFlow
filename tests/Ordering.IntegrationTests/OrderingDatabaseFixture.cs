using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using TicketFlow.Ordering.Infrastructure.Persistence;
using TicketFlow.SharedKernel.DomainEvents;
using TicketFlow.SharedKernel.Infrastructure.Interceptors;
using Xunit;

namespace TicketFlow.Ordering.IntegrationTests;

// WHY a fixture: starting Postgres takes seconds, so we start ONE container
// and share it with every test in the class.
public sealed class OrderingDatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // WHY real migrations: the unique index on ReservationId exists only because of
        // them. Creating tables another way would test a different database.
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    // WHY a new DbContext each time: a fresh one reads what was really saved,
    // instead of reusing EF's in-memory cache.
    public OrderingDbContext CreateDbContext(IDomainEventDispatcher? dispatcher = null)
    {
        var options = new DbContextOptionsBuilder<OrderingDbContext>()
            .UseNpgsql(_postgres.GetConnectionString(),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", OrderingDbContext.Schema))
            .AddInterceptors(new SavedChangesInterceptor(dispatcher ?? new LoggingDomainEventDispatcher())).Options;

        return new OrderingDbContext(options);
    }
}
