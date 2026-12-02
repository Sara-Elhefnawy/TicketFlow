using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketFlow.Ordering.Infrastructure.Persistence;

public sealed class OrderingDbContextFactory : IDesignTimeDbContextFactory<OrderingDbContext>
{
    public OrderingDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        var optionsBuilder = new DbContextOptionsBuilder<OrderingDbContext>();

        optionsBuilder.UseNpgsql(connectionString,
            npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", OrderingDbContext.Schema));

        return new OrderingDbContext(optionsBuilder.Options);
    }
}
