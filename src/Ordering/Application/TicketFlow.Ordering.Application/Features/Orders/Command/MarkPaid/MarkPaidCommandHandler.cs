using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.MarkPaid;

public sealed class MarkPaidCommandHandler(IOrderingDbContext dbContext)
{
    public async Task<Result> Handle(MarkPaidCommand request, CancellationToken ct)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);
        if (order is null)
            return OrderErrors.NotFound;

        var result = order.MarkPaid(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);

        return result;
    }
}
