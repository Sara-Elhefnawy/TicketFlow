using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;
using TicketFlow.Ordering.Domain;
using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Ordering.IntegrationTests;

public sealed class CancelOrderTests(OrderingDatabaseFixture fixture) : IClassFixture<OrderingDatabaseFixture>
{
    [Fact]
    public async Task Cancels_pending_order()
    {
        var orderId = await SeedAsync(OrderStatus.Pending);

        await using var db = fixture.CreateDbContext();
        var result = await new CancelOrderCommandHandler(db).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Orders.SingleAsync(o => o.Id == orderId);
        Assert.Equal(OrderStatus.Cancelled, saved.Status);
    }

    [Fact]
    public async Task Fails_when_order_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CancelOrderCommandHandler(db).Handle(
            new CancelOrderCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_order_is_paid()
    {
        var orderId = await SeedAsync(OrderStatus.Paid);

        await using var db = fixture.CreateDbContext();
        var result = await new CancelOrderCommandHandler(db).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelPaidOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(OrderStatus.Paid, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Fails_when_order_is_already_cancelled()
    {
        var orderId = await SeedAsync(OrderStatus.Cancelled);

        await using var db = fixture.CreateDbContext();
        var result = await new CancelOrderCommandHandler(db).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelNonPendingOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(OrderStatus.Cancelled, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
    }

    [Fact]
    public async Task Fails_when_order_is_expired()
    {
        var orderId = await SeedAsync(OrderStatus.Expired);

        await using var db = fixture.CreateDbContext();
        var result = await new CancelOrderCommandHandler(db).Handle(
            new CancelOrderCommand(orderId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.CannotCancelNonPendingOrder.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(OrderStatus.Expired, (await verifyDb.Orders.SingleAsync(o => o.Id == orderId)).Status);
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
