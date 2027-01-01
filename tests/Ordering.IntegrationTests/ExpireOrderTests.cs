using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Application.Features.Orders.Command.Expire;
using TicketFlow.Ordering.Domain;
using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Ordering.IntegrationTests;

public sealed class ExpireOrderTests(OrderingDatabaseFixture fixture) : IClassFixture<OrderingDatabaseFixture>
{
    [Fact]
    public async Task Expires_pending_order_after_deadline()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        await using (var db = fixture.CreateDbContext())
        {
            var order = await db.Orders.SingleAsync(o => o.Id == orderId);
            db.Entry(order).Property("PaymentDeadlineUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        await using var verifyDb = fixture.CreateDbContext();
        var result = await new ExpireOrderCommandHandler(verifyDb, new ExpireOrderCommandValidator()).Handle(
            new ExpireOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var assertDb = fixture.CreateDbContext();
        Assert.Equal(OrderStatus.Expired, (await assertDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Fails_when_order_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new ExpireOrderCommandHandler(db, new ExpireOrderCommandValidator()).Handle(
            new ExpireOrderCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_order_is_paid()
    {
        var orderId = await SeedAsync(OrderStatus.Paid);
        await AssertNonPendingAsync(orderId, OrderStatus.Paid);
    }

    [Fact]
    public async Task Fails_when_order_is_cancelled()
    {
        var orderId = await SeedAsync(OrderStatus.Cancelled);
        await AssertNonPendingAsync(orderId, OrderStatus.Cancelled);
    }

    [Fact]
    public async Task Fails_when_order_is_already_expired()
    {
        var orderId = await SeedAsync(OrderStatus.Expired);
        await AssertNonPendingAsync(orderId, OrderStatus.Expired);
    }

    [Fact]
    public async Task Fails_when_payment_deadline_has_not_passed()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        await using var db = fixture.CreateDbContext();
        var result = await new ExpireOrderCommandHandler(db, new ExpireOrderCommandValidator()).Handle(
            new ExpireOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.PaymentDeadlineNotPassed.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(OrderStatus.Pending, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    private async Task AssertNonPendingAsync(Guid orderId, OrderStatus expectedStatus)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new ExpireOrderCommandHandler(db, new ExpireOrderCommandValidator()).Handle(
            new ExpireOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotExpireNonPendingOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(expectedStatus, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    private async Task<Guid> SeedAsync(OrderStatus status)
    {
        var created = Order.Create(
            Guid.NewGuid(), new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10), DateTime.UtcNow);
        Assert.True(created.IsSuccess);
        var order = created.Value;

        if (status == OrderStatus.Paid)
            Assert.True(order.MarkPaid(DateTime.UtcNow).IsSuccess);
        if (status == OrderStatus.Cancelled)
            Assert.True(order.Cancel().IsSuccess);
        if (status == OrderStatus.Expired)
            Assert.True(order.Expire(DateTime.UtcNow.AddMinutes(11)).IsSuccess);

        await using var db = fixture.CreateDbContext();
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.Id;
    }
}
