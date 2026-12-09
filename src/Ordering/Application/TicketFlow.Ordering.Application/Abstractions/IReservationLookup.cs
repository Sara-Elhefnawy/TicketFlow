using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Ordering.Application.Abstractions;

public interface IReservationLookup
{
    Task<ReservationDetails?> FindAsync(Guid reservationId, CancellationToken ct);
}

public sealed record ReservationDetails(Money Total, DateTime HoldExpiresAtUtc);
