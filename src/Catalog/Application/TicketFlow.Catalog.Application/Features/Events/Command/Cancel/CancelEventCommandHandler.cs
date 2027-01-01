using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Cancel;

public sealed class CancelEventCommandHandler(ICatalogDbContext dbContext, IValidator<CancelEventCommand> validator)
{
    public async Task<Result> Handle(CancelEventCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var eventEntity = await dbContext.Events.FirstOrDefaultAsync(e => e.Id == request.EventId, ct);
        if (eventEntity is null)
            return EventErrors.NotFound;

        var result = eventEntity.Cancel();
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);
        return result;
    }
}
