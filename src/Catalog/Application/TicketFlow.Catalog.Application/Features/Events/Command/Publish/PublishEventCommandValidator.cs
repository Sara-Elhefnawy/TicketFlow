using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Publish;

public sealed class PublishEventCommandValidator : AbstractValidator<PublishEventCommand>
{
    public PublishEventCommandValidator()
    {
        RuleFor(e => e.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Event.Id");
    }
}
