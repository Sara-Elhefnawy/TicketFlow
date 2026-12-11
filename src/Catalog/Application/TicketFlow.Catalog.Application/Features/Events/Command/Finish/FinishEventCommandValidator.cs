using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Finish;

public sealed class FinishEventCommandValidator : AbstractValidator<FinishEventCommand>
{
    public FinishEventCommandValidator()
    {
        RuleFor(e => e.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Event.Id");
    }
}
