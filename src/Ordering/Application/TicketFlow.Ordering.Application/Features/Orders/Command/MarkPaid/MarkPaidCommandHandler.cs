using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.MarkPaid;

public sealed class MarkPaidCommandHandler(IOrderingDbContext dbContext, IValidator<MarkPaidCommand> validator)
{
    public async Task<Result> Handle(MarkPaidCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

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
