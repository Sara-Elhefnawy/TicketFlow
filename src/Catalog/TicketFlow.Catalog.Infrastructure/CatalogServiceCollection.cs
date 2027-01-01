using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.Catalog.Infrastructure.Readers;
using TicketFlow.SharedKernel.Infrastructure.Interceptors;

namespace TicketFlow.Catalog.Infrastructure;

public static class CatalogServiceCollection
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        services.AddDbContext<CatalogDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<SavedChangesInterceptor>());

            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema));
        });

        services.AddScoped<ICatalogDbContext>(provider => provider.GetRequiredService<CatalogDbContext>());

        services.AddValidatorsFromAssemblyContaining<GetAllEventsQuery>();

        services.AddScoped<IEventReader, EventReader>();
        services.AddScoped<IVenueReader, VenueReader>();
        services.AddScoped<ISeatReader, SeatReader>();

        return services;
    }
}
