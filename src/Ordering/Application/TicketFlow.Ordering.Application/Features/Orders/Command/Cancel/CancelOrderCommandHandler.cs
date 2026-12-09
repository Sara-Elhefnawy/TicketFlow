using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;

public sealed class CancelOrderCommandHandler(IOrderingDbContext dbContext)
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);
        if (order is null)
            return OrderErrors.NotFound;

        var result = order.Cancel();
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);

        return result;
    }
}
