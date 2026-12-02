using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.Catalog.Infrastructure.Persistence.Seeding;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                       ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection first.");

var options = new DbContextOptionsBuilder<CatalogDbContext>()
    .UseNpgsql(connectionString, npgsql =>
        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema))
    .Options;

await using var db = new CatalogDbContext(options);

await CatalogSeeder.SeedAsync(db, DateTime.UtcNow);
Console.WriteLine("Catalog seed finished (existing data is left untouched).");
