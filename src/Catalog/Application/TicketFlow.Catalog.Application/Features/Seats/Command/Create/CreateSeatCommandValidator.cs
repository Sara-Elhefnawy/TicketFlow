using FluentValidation;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Application.Features.Seats.Command.Create;

public sealed class CreateSeatCommandValidator : AbstractValidator<CreateSeatCommand>
{
    public CreateSeatCommandValidator()
    {
        RuleFor(s => s.VenueId).NotEmpty().WithMessage("Venue Id is required").WithErrorCode("Seat.VenueId");

        RuleFor(s => s.Row).NotEmpty().WithMessage("Seat row is required").WithErrorCode("Seat.Row");

        RuleFor(s => s.Row).MaximumLength(Seat.RowMaxLength)
            .WithMessage($"Seat row cannot exceed {Seat.RowMaxLength} characters").WithErrorCode("Seat.Row");

        RuleFor(s => s.Number).GreaterThan(0).WithMessage("Seat number must be positive").WithErrorCode("Seat.Number");

        RuleFor(s => s.Section).NotEmpty().WithMessage("Seat section is required").WithErrorCode("Seat.Section");

        RuleFor(s => s.Section).MaximumLength(Seat.SectionMaxLength)
            .WithMessage($"Seat section cannot exceed {Seat.SectionMaxLength} characters")
            .WithErrorCode("Seat.Section");
    }
}
