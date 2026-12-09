using FluentValidation;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Create;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(o => o.ReservationId).NotEmpty().WithMessage("Order Reservation Id is required").WithErrorCode("Order.ReservationId");
    }
}
