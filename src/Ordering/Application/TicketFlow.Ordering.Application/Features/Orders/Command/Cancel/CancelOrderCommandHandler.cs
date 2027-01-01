using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;

public sealed class CancelOrderCommandHandler(IOrderingDbContext dbContext, IValidator<CancelOrderCommand> validator)
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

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
