using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Catalog.Application;

namespace TicketFlow.Catalog.Infrastructure.Persistence;

public static class CatalogServiceCollection
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        serviceCollection.AddDbContext<CatalogDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema));
        });

        serviceCollection.AddScoped<ICatalogDbContext>(provider => provider.GetRequiredService<CatalogDbContext>());

        return serviceCollection;
    }
}
