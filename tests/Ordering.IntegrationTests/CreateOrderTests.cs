using Microsoft.EntityFrameworkCore;
using TicketFlow.Ordering.Application.Abstractions;
using TicketFlow.Ordering.Application.Features.Orders.Command.Create;
using TicketFlow.Ordering.Domain;
using TicketFlow.Ordering.Domain.Enums;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Ordering.IntegrationTests;

public sealed class CreateOrderTests(OrderingDatabaseFixture fixture) : IClassFixture<OrderingDatabaseFixture>
{
    [Fact]
    public async Task Creates_pending_order_when_reservation_exists()
    {
        var reservationId = Guid.NewGuid(); // unique per test, so tests can't affect each other
        var handler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10)));

        var result = await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        // Read with a NEW context to prove the order was really saved.
        await using var db = fixture.CreateDbContext();
        var saved = await db.Orders.SingleAsync(o => o.ReservationId == reservationId);
        Assert.Equal(OrderStatus.Pending, saved.Status);
        Assert.Equal(500m, saved.Total.Amount);
    }

    [Fact]
    public async Task Fails_and_saves_nothing_when_reservation_not_found()
    {
        var reservationId = Guid.NewGuid();
        var handler = CreateHandler(reservation: null);

        var result = await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.ReservationNotFound.Code, result.Error!.Code);

        await using var db = fixture.CreateDbContext();
        Assert.False(await db.Orders.AnyAsync(o => o.ReservationId == reservationId));
    }

    [Fact]
    public async Task Fails_when_the_reservation_already_has_an_order()
    {
        var reservationId = Guid.NewGuid();
        var handler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10)));
        await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        var second = await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(second.IsFailure);
        Assert.Equal(OrderErrors.AlreadyExists.Code, second.Error!.Code);

        await using var db = fixture.CreateDbContext();
        Assert.Equal(1, await db.Orders.CountAsync(o => o.ReservationId == reservationId));
    }

    [Fact]
    public async Task Fails_when_reservation_id_is_empty()
    {
        var handler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10)));

        var result = await handler.Handle(new CreateOrderCommand(Guid.Empty), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.InvalidReservationId.Code, result.Error!.Code);

        await using var db = fixture.CreateDbContext();
        Assert.False(await db.Orders.AnyAsync(o => o.ReservationId == Guid.Empty));
    }

    [Fact]
    public async Task Fails_when_total_is_not_positive()
    {
        var reservationId = Guid.NewGuid();
        var handler = CreateHandler(new ReservationDetails(new Money(0m, "EGP"), DateTime.UtcNow.AddMinutes(10)));

        var result = await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.TotalMustBePositive.Code, result.Error!.Code);

        await using var db = fixture.CreateDbContext();
        Assert.False(await db.Orders.AnyAsync(o => o.ReservationId == reservationId));
    }

    [Fact]
    public async Task Fails_when_payment_deadline_is_not_in_future()
    {
        var reservationId = Guid.NewGuid();
        var handler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(-1)));

        var result = await handler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.InvalidPaymentDeadline.Code, result.Error!.Code);

        await using var db = fixture.CreateDbContext();
        Assert.False(await db.Orders.AnyAsync(o => o.ReservationId == reservationId));
    }

    [Fact]
    public async Task Create_fails_when_reservation_was_cancelled()
    {
        var reservationId = Guid.NewGuid();
        var createHandler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10)));
        var created = await createHandler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);
        Assert.True(created.IsSuccess);

        await using (var db = fixture.CreateDbContext())
        {
            var order = await db.Orders.SingleAsync(o => o.ReservationId == reservationId);
            Assert.True(order.Cancel().IsSuccess);
            await db.SaveChangesAsync();
        }

        var second = await createHandler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(second.IsFailure);
        Assert.Equal(OrderErrors.AlreadyExists.Code, second.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(1, await verifyDb.Orders.CountAsync(o => o.ReservationId == reservationId));
    }

    [Fact]
    public async Task Create_fails_when_reservation_was_expired()
    {
        var reservationId = Guid.NewGuid();
        var createHandler = CreateHandler(new ReservationDetails(new Money(500m, "EGP"), DateTime.UtcNow.AddMinutes(10)));
        var created = await createHandler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);
        Assert.True(created.IsSuccess);

        await using (var db = fixture.CreateDbContext())
        {
            var order = await db.Orders.SingleAsync(o => o.ReservationId == reservationId);
            Assert.True(order.Expire(DateTime.UtcNow.AddMinutes(11)).IsSuccess);
            await db.SaveChangesAsync();
        }

        var second = await createHandler.Handle(new CreateOrderCommand(reservationId), CancellationToken.None);

        Assert.True(second.IsFailure);
        Assert.Equal(OrderErrors.AlreadyExists.Code, second.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(1, await verifyDb.Orders.CountAsync(o => o.ReservationId == reservationId));
    }

    // A new handler and DbContext per call, like a real request.
    private CreateOrderCommandHandler CreateHandler(ReservationDetails? reservation) =>
        new(fixture.CreateDbContext(), new StubReservationLookup(reservation), new CreateOrderCommandValidator());

    // WHY a stub, not the fake from Infrastructure: each test decides what the
    // "other module" answers, including "not found".
    private sealed class StubReservationLookup(ReservationDetails? details) : IReservationLookup
    {
        public Task<ReservationDetails?> FindAsync(Guid reservationId, CancellationToken ct) =>
            Task.FromResult(details);
    }
}
