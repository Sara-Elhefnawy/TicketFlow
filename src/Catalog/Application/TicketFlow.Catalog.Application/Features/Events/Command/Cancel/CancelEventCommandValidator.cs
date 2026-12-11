using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Cancel;

public sealed class CancelEventCommandValidator : AbstractValidator<CancelEventCommand>
{
    public CancelEventCommandValidator()
    {
        RuleFor(e => e.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Event.Id");
    }
}
