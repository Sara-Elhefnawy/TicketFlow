using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Domain;
using TicketFlow.SharedKernel.DomainEvents;

namespace TicketFlow.Catalog.Infrastructure.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options), ICatalogDbContext
{
    public const string Schema = "catalog";

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Seat> Seats => Set<Seat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // AggregateRoot exposes IReadOnlyList<DomainEvent> DomainEvents.
        // EF sees a collection of a class type and tries to map DomainEvent as an entity, which fails with a primary key error.
        modelBuilder.Ignore<DomainEvent>();

        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
    }
}
