using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.Catalog.Infrastructure.Persistence.Seeding;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var options = new DbContextOptionsBuilder<CatalogDbContext>()
    .UseNpgsql(connectionString, npgsql =>
        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema))
    .Options;

await using var db = new CatalogDbContext(options);

await CatalogSeeder.SeedAsync(db, DateTime.UtcNow);
Console.WriteLine("Catalog seed finished (existing data is left untouched).");
