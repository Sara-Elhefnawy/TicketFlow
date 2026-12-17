using Microsoft.Extensions.DependencyInjection;
using TicketFlow.SharedKernel.DomainEvents;
using TicketFlow.SharedKernel.Infrastructure.Interceptors;

namespace TicketFlow.SharedKernel.Infrastructure;

public static class SharedKernelServiceCollection
{
    public static IServiceCollection AddSharedKernelInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<SavedChangesInterceptor>(serviceProvider =>
            new SavedChangesInterceptor(serviceProvider.GetRequiredService<IDomainEventDispatcher>()));

        services.AddSingleton<IDomainEventDispatcher, LoggingDomainEventDispatcher>();

        return services;
    }
}
