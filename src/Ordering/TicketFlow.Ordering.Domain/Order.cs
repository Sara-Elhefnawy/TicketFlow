using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.Ordering.Domain.Events;
using TicketFlow.SharedKernel;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Ordering.Domain;

// Note the events reference ReservationId (a Guid), not a Reservation object.
// Aggregates in different modules only know each other by id.
public sealed class Order : AggregateRoot<Guid>
{
    public Guid ReservationId { get; private set; }
    public Money Total { get; private set; } = default!;
    public OrderStatus Status { get; private set; }

    // Until when the customer can pay (matches the reservation hold time).
    public DateTime PaymentDeadlineUtc { get; private set; }

    private Order() {}

    public static Result<Order> Create(Guid reservationId, Money total, DateTime paymentDeadlineUtc)
    {
        if (reservationId == Guid.Empty)
            return OrderErrors.InvalidReservationId;

        if (total.Amount <= 0)
            return OrderErrors.TotalMustBePositive;

        if (paymentDeadlineUtc <= DateTime.UtcNow)
            return OrderErrors.InvalidPaymentDeadline;

        var order = new Order
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            Total = total,
            PaymentDeadlineUtc = paymentDeadlineUtc,
            Status = OrderStatus.Pending
        };

        order.Raise(new OrderCreated(order.Id, reservationId, total));

        return Result<Order>.Created(order);
    }

    public Result MarkPaid(DateTime nowUtc)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotPayNonPendingOrder;

        if (nowUtc >= PaymentDeadlineUtc)
            return OrderErrors.PaymentDeadlinePassed;

        Status = OrderStatus.Paid;
        Raise(new OrderPaid(Id, ReservationId));

        return Result.NoContent();
    }

    public Result Cancel()
    {
        if (Status == OrderStatus.Paid)
            return OrderErrors.CannotCancelPaidOrder;

        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotCancelNonPendingOrder;

        Status = OrderStatus.Cancelled;
        Raise(new OrderCancelled(Id, ReservationId));

        return Result.NoContent();
    }

    public Result Expire(DateTime nowUtc)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotExpireNonPendingOrder;

        if (nowUtc < PaymentDeadlineUtc)
            return OrderErrors.PaymentDeadlineNotPassed;

        Status = OrderStatus.Expired;
        Raise(new OrderExpired(Id, ReservationId));

        return Result.Ok();
    }
}
