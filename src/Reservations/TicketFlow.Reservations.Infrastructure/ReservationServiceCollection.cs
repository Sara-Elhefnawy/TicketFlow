using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Reservations.Infrastructure.Persistence;
using TicketFlow.Reservations.Application;
using TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;
using TicketFlow.Reservations.Application.Readers;
using TicketFlow.Reservations.Infrastructure.Readers;
using TicketFlow.SharedKernel.Infrastructure.Interceptors;

namespace TicketFlow.Reservations.Infrastructure;

public static class ReservationServiceCollection
{
    public static IServiceCollection AddReservationModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Default Connection string is missing");

        services.AddDbContext<ReservationsDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<SavedChangesInterceptor>());

            options.UseNpgsql(connectionString,
                npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", ReservationsDbContext.Schema));
        });

        services.AddScoped<IReservationDbContext>(provider => provider.GetRequiredService<ReservationsDbContext>());

        services.AddScoped<IReservationReader, ReservationReader>();

        services.AddValidatorsFromAssemblyContaining<GetUnavailableSeatsQuery>();

        return services;
    }
}
