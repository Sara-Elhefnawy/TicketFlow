using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;
using TicketFlow.Ordering.Domain;
using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.Ordering.Domain.Events;
using TicketFlow.SharedKernel.DomainEvents;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Ordering.IntegrationTests;

public sealed class CancelOrderTests(OrderingDatabaseFixture fixture) : IClassFixture<OrderingDatabaseFixture>
{
    private IDomainEventDispatcher fakeDispatcher = new FakeDispatcher();

    private sealed class FakeDispatcher : IDomainEventDispatcher
    {
        public List<DomainEvent> Received { get; } = new();
        public bool ShouldThrow { get; set; }

        public Task DispatchAsync(IReadOnlyList<DomainEvent> events, CancellationToken ct = default)
        {
            if (ShouldThrow) throw new InvalidOperationException("boom");
            Received.AddRange(events);
            return Task.CompletedTask;
        }
    }

    private async Task<Guid> SeedAsync(OrderStatus status, Guid? reservationId = null)
    {
        var created = Order.Create(reservationId ?? Guid.NewGuid(), new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10),
            DateTime.UtcNow);
        Assert.True(created.IsSuccess);
        var order = created.Value;

        if (status == OrderStatus.Paid)
            Assert.True(order.MarkPaid(DateTime.UtcNow).IsSuccess);
        if (status == OrderStatus.Cancelled)
            Assert.True(order.Cancel().IsSuccess);
        if (status == OrderStatus.Expired)
            Assert.True(order.Expire(DateTime.UtcNow.AddMinutes(11)).IsSuccess);

        await using var db = fixture.CreateDbContext(fakeDispatcher);
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.Id;
    }

    [Fact]
    public async Task Cancels_pending_order()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        await using var db = fixture.CreateDbContext(fakeDispatcher);
        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext(fakeDispatcher);
        var saved = await verifyDb.Orders.SingleAsync(o => o.Id == orderId);
        Assert.Equal(OrderStatus.Cancelled, saved.Status);
    }

    [Fact]
    public async Task Fails_when_order_not_found()
    {
        await using var db = fixture.CreateDbContext(fakeDispatcher);
        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_order_is_paid()
    {
        var orderId = await SeedAsync(OrderStatus.Paid);

        await using var db = fixture.CreateDbContext(fakeDispatcher);
        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelPaidOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext(fakeDispatcher);
        Assert.Equal(OrderStatus.Paid, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Fails_when_order_is_already_cancelled()
    {
        var orderId = await SeedAsync(OrderStatus.Cancelled);

        await using var db = fixture.CreateDbContext(fakeDispatcher);
        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelNonPendingOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext(fakeDispatcher);
        Assert.Equal(OrderStatus.Cancelled, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Fails_when_order_is_expired()
    {
        var orderId = await SeedAsync(OrderStatus.Expired);

        await using var db = fixture.CreateDbContext(fakeDispatcher);
        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelNonPendingOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext(fakeDispatcher);
        Assert.Equal(OrderStatus.Expired, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Dispatches_OrderCancelled_then_clears_events()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        var fake = new FakeDispatcher();
        await using var db = fixture.CreateDbContext(fake);

        var result = await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(fake.Received);
        Assert.IsType<OrderCancelled>(fake.Received[0]);

        // WHY Local: the handler loaded the order into THIS context, so it is still tracked.
        // A fresh context would load a new object with an empty list and pass even if clearing were broken.
        Assert.Single(db.Orders.Local);
        Assert.All(db.Orders.Local, o => Assert.Empty(o.DomainEvents));
    }

    [Fact]
    public async Task Saving_again_does_not_dispatch_again()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        var fake = new FakeDispatcher();
        await using var db = fixture.CreateDbContext(fake);

        await new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(new CancelOrderCommand(orderId), CancellationToken.None);
        Assert.Single(fake.Received);

        // WHY: the events were cleared after the first dispatch, so a second save has nothing to send.
        await db.SaveChangesAsync();

        Assert.Single(fake.Received);
    }

// The data IS committed, but the dispatcher failed afterwards.
// This is the "saved but not fully published" window that Phase 6's outbox closes.
    [Fact]
    public async Task When_dispatcher_fails_after_save_order_stays_cancelled_and_events_are_kept()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        var fake = new FakeDispatcher { ShouldThrow = true };
        await using var db = fixture.CreateDbContext(fake);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CancelOrderCommandHandler(db, new CancelOrderCommandValidator()).Handle(new CancelOrderCommand(orderId), CancellationToken.None));

        await using var verifyDb = fixture.CreateDbContext(new FakeDispatcher());
        var saved = await verifyDb.Orders.SingleAsync(o => o.Id == orderId);
        Assert.Equal(OrderStatus.Cancelled, saved.Status);

        // WHY kept: clearing happens only after a successful dispatch, so the events wait for a retry.
        var tracked = Assert.Single(db.Orders.Local);
        Assert.Contains(tracked.DomainEvents, e => e is OrderCancelled);
    }

    [Fact]
    public async Task When_save_fails_nothing_is_dispatched_and_events_are_kept()
    {
        var reservationId = Guid.NewGuid();
        await SeedAsync(OrderStatus.Pending, reservationId);

        var fake = new FakeDispatcher();
        await using var db = fixture.CreateDbContext(fake);

        // A second order for the same reservation breaks the unique index.
        // Cancel() guarantees the new order carries an event.
        var duplicate = Order.Create(reservationId, new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10),
            DateTime.UtcNow).Value;
        Assert.True(duplicate.Cancel().IsSuccess);
        db.Orders.Add(duplicate);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        // WHY: a failed save never reaches the interceptor's "after save" method.
        Assert.Empty(fake.Received);
        Assert.Contains(duplicate.DomainEvents, e => e is OrderCancelled);
    }
}
