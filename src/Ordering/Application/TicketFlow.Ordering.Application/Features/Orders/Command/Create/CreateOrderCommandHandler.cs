using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Application.Abstractions;
using TicketFlow.Ordering.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Create;

public sealed class CreateOrderCommandHandler(IOrderingDbContext dbContext, IReservationLookup reservations)
{
    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var reservation = await reservations.FindAsync(request.ReservationId, ct);
        if (reservation is null)
            return OrderErrors.ReservationNotFound;

        // One reservation must not be charged twice.
        if (await dbContext.Orders.AnyAsync(o => o.ReservationId == request.ReservationId, ct))
            return OrderErrors.AlreadyExists;

        var order = Order.Create(request.ReservationId, reservation.Total, reservation.HoldExpiresAtUtc, DateTime.UtcNow);
        if (order.IsFailure)
            return order.Error!;

        dbContext.Orders.Add(order.Value);
        await dbContext.SaveChangesAsync(ct);

        return Result<Guid>.Created(order.Value.Id);
    }
}
