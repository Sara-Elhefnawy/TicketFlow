using TicketFlow.Ordering.Domain;
using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.Ordering.Domain.Events;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Ordering.Tests;

public class OrderTests
{
    private static readonly DateTime _now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime _deadline = _now.AddMinutes(10);

    private static Result<Order> NewOrder() => Order.Create(Guid.NewGuid(), new Money(100, "EGP"), _deadline);

    [Fact]
    public void Create_starts_pending_and_raises_event()
    {
        var order = NewOrder();

        Assert.Equal(OrderStatus.Pending, order.Value.Status);
        Assert.IsType<OrderCreated>(Assert.Single(order.Value.DomainEvents));
    }

    [Fact]
    public void Create_with_zero_total_fails()
    {
        var order = Order.Create(Guid.NewGuid(), new Money(0, "EGP"), _deadline);

        Assert.True(order.IsFailure);
        Assert.Equal(OrderErrors.TotalMustBePositive, order.Error);
        Assert.Throws<InvalidOperationException>(() => order.Value);
    }

    [Fact]
    public void MarkPaid_before_deadline_succeeds_and_raises_event()
    {
        var order = NewOrder().Value;

        var result = order.MarkPaid(_now.AddMinutes(5));

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.True(result.IsSuccess);
        Assert.IsType<OrderPaid>(order.DomainEvents.Last());
    }

    [Fact]
    public void Paying_an_expired_order_throws()
    {
        var order = NewOrder().Value;

        var result = order.MarkPaid(_deadline.AddSeconds(1));

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.PaymentDeadlinePassed, result.Error);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void Paying_after_status_expired_fails()
    {
        var order = NewOrder().Value;
        order.Expire(_deadline);

        var result = order.MarkPaid(_deadline.AddSeconds(1));

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotPayNonPendingOrder, result.Error);
    }

    [Fact]
    public void Paying_a_cancelled_order_fails()
    {
        var order = NewOrder().Value;
        order.Cancel();

        var result = order.MarkPaid(_now);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotPayNonPendingOrder, result.Error);
    }

    [Fact]
    public void Paying_twice_fails()
    {
        var order = NewOrder().Value;
        order.MarkPaid(_now);

        var result = order.MarkPaid(_now);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotPayNonPendingOrder, result.Error);
    }

    [Fact]
    public void Cancelling_a_paid_order_fails()
    {
        var order = NewOrder().Value;
        order.MarkPaid(_now);

        var result = order.Cancel();

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelPaidOrder, result.Error);
        Assert.Contains("paid order cannot be cancelled", result.Error?.Message);
    }

    [Fact]
    public void Cancelling_a_pending_order_succeeds_and_raises_event()
    {
        var order = NewOrder().Value;

        var result = order.Cancel();

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.IsType<OrderCancelled>(order.DomainEvents.Last());
    }

    [Fact]
    public void Cancelling_twice_fails()
    {
        var order = NewOrder().Value;
        order.Cancel();

        var result = order.Cancel();

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelNonPendingOrder, result.Error);
    }

    [Fact]
    public void Expire_before__deadline_fails()
    {
        var order = NewOrder().Value;

        var result = order.Expire(_now.AddMinutes(5));

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.PaymentDeadlineNotPassed, result.Error);
    }

    [Fact]
    public void Expiring_a_paid_order_fails()
    {
        var order = NewOrder().Value;
        order.MarkPaid(_now);

        var result = order.Expire(_deadline.AddMinutes(1));

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotExpireNonPendingOrder, result.Error);
    }
}
