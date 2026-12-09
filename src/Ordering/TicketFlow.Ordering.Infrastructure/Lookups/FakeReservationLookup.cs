using TicketFlow.Ordering.Application.Abstractions;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Ordering.Infrastructure.Lookups;

public sealed class FakeReservationLookup : IReservationLookup
{
    public Task<ReservationDetails?> FindAsync(Guid reservationId, CancellationToken ct) =>
        Task.FromResult<ReservationDetails?>(new ReservationDetails(new Money(500m, "EGP"),
            DateTime.UtcNow.AddMinutes(10)));
}
