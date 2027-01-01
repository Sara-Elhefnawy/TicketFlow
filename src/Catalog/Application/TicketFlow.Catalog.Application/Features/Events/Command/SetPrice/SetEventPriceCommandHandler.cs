using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;

public sealed class SetEventPriceCommandHandler(ICatalogDbContext dbContext, IValidator<SetEventPriceCommand> validator)
{
    public async Task<Result> Handle(SetEventPriceCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var eventEntity = await dbContext.Events.FirstOrDefaultAsync(e => e.Id == request.EventId, ct);
        if (eventEntity is null)
            return EventErrors.NotFound;

        var result = eventEntity.SetPrice(request.Section, new Money(request.Amount, request.Currency));
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);
        return result;
    }
}
