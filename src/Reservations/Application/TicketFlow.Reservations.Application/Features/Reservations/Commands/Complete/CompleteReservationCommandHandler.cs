using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Complete;

public sealed class CompleteReservationCommandHandler(IReservationDbContext dbContext)
{
    public async Task<Result> Handle(CompleteReservationCommand request, CancellationToken ct)
    {
        var reservation = await dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == request.ReservationId, ct);
        if (reservation is null)
            return ReservationErrors.ReservationNotFound;

        var result = reservation.Complete(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);

        return result;
    }
}
