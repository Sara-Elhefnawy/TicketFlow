using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Ordering.Application;
using TicketFlow.Ordering.Application.Features.Orders.Command.Create;
using TicketFlow.Ordering.Application.Abstractions;
using TicketFlow.Ordering.Infrastructure.Lookups;
using TicketFlow.Ordering.Infrastructure.Persistence;
using TicketFlow.SharedKernel.Infrastructure.Interceptors;

namespace TicketFlow.Ordering.Infrastructure;

public static class OrderingServiceCollection
{
    public static IServiceCollection AddOrderingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        services.AddDbContext<OrderingDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<SavedChangesInterceptor>());

            options.UseNpgsql(connectionString,
                npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", OrderingDbContext.Schema));
        });

        services.AddScoped<IOrderingDbContext>(sp => sp.GetRequiredService<OrderingDbContext>());

        services.AddScoped<IReservationLookup, FakeReservationLookup>();

        services.AddValidatorsFromAssemblyContaining<CreateOrderCommand>();

        return services;
    }
}
