using FluentValidation;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;

public sealed class SetEventPriceCommandValidator : AbstractValidator<SetEventPriceCommand>
{
    public SetEventPriceCommandValidator()
    {
        RuleFor(p => p.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Event.Id");

        RuleFor(p => p.Section).NotEmpty().WithMessage("Price section is required").WithErrorCode("EventPrice.Section");

        RuleFor(p => p.Section).MaximumLength(EventPrice.SectionMaxLength)
            .WithMessage($"Price section cannot exceed {EventPrice.SectionMaxLength} characters")
            .WithErrorCode("EventPrice.Section");

        RuleFor(p => p.Amount).GreaterThan(0).WithMessage("Price must be greater than zero")
            .WithErrorCode("EventPrice.Invalid");

        RuleFor(p => p.Currency).NotEmpty().WithMessage("Currency is required").WithErrorCode("Money.Currency");

        RuleFor(p => p.Currency).Length(3).WithMessage("Currency must be a 3-letter code")
            .WithErrorCode("Money.Currency");

        RuleFor(p => p.Currency).Matches("^[A-Za-z]{3}$").WithMessage("Currency must contain only letters")
            .WithErrorCode("Money.Currency");
    }
}
