using FluentValidation;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Application.Features.Events.Command.Create;

public sealed class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(e => e.Title).NotEmpty().WithMessage("Event title is required").WithErrorCode("Event.Title");

        RuleFor(e => e.Title).MaximumLength(Event.TitleMaxLength)
            .WithMessage($"Event title cannot exceed {Event.TitleMaxLength} characters").WithErrorCode("Event.Title");

        RuleFor(e => e.Description).NotEmpty().WithMessage("Event description is required")
            .WithErrorCode("Event.Description");

        RuleFor(e => e.Description).MaximumLength(Event.DescriptionMaxLength)
            .WithMessage($"Event description cannot exceed {Event.DescriptionMaxLength} characters")
            .WithErrorCode("Event.Description");

        RuleFor(e => e.VenueId).NotEmpty().WithMessage("Venue Id is required").WithErrorCode("Event.Venue.Id");

        RuleFor(e => e.StartsAtUtc).GreaterThan(DateTime.UtcNow).WithMessage("Start date must be in the future")
            .WithErrorCode("Event.StartsAtUtc");
    }
}
