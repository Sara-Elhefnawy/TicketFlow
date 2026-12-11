using FluentValidation;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Application.Features.Venues.Command.Create;

public sealed class CreateVenueCommandValidator : AbstractValidator<CreateVenueCommand>
{
    public CreateVenueCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty()
            .WithMessage("Venue name is required")
            .WithErrorCode("Venue.Name");
        RuleFor(v => v.Name)
            .MaximumLength(Venue.NameMaxLength)
            .WithMessage($"Venue name cannot exceed {Venue.NameMaxLength} characters")
            .WithErrorCode("Venue.Name");

        RuleFor(v => v.City)
            .NotEmpty()
            .WithMessage("Venue city is required")
            .WithErrorCode("Venue.City");
        RuleFor(v => v.City)
            .MaximumLength(Venue.CityMaxLength)
            .WithMessage($"Venue city cannot exceed {Venue.CityMaxLength} characters")
            .WithErrorCode("Venue.City");

        RuleFor(v => v.Address)
            .NotEmpty()
            .WithMessage("Venue address is required")
            .WithErrorCode("Venue.Address");
        RuleFor(v => v.Address)
            .MaximumLength(Venue.AddressMaxLength)
            .WithMessage($"Venue address cannot exceed {Venue.AddressMaxLength} characters")
            .WithErrorCode("Venue.Address");
    }
}
