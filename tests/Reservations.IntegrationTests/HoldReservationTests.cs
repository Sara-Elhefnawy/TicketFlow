using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;
using TicketFlow.Reservations.Domain;
using TicketFlow.Reservations.Domain.Enums;
using Xunit;

namespace TicketFlow.Reservations.IntegrationTests;

public sealed class HoldReservationTests(ReservationsDatabaseFixture fixture) : IClassFixture<ReservationsDatabaseFixture>
{
    [Fact]
    public async Task Holds_seats_and_persists_active_seat_rows()
    {
        var eventId = Guid.NewGuid();
        var seatIds = new[] { Guid.NewGuid(), Guid.NewGuid() };

        await using var db = fixture.CreateDbContext();
        var result = await new HoldReservationCommandHandler(db, new HoldReservationCommandValidator()).HandleAsync(
            new HoldReservationCommand(Guid.NewGuid(), eventId, seatIds), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Reservations
            .Include(r => r.Seats)
            .SingleAsync(r => r.Id == result.Value);

        Assert.Equal(ReservationStatus.Active, saved.Status);
        Assert.Equal(2, saved.Seats.Count);
        Assert.All(saved.Seats, seat =>
        {
            Assert.Equal(eventId, seat.EventId);
            Assert.True(seat.IsActive);
        });
    }

    [Fact]
    public async Task Fails_when_no_seats_selected()
    {
        await using var db = fixture.CreateDbContext();
        var before = await db.Reservations.CountAsync();
        var result = await new HoldReservationCommandHandler(db, new HoldReservationCommandValidator()).HandleAsync(
            new HoldReservationCommand(Guid.NewGuid(), Guid.NewGuid(), []), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.NoSeatsSelected.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Reservations.CountAsync());
    }

    [Fact]
    public async Task Fails_when_duplicate_seats_requested()
    {
        var seatId = Guid.NewGuid();
        await using var db = fixture.CreateDbContext();
        var before = await db.Reservations.CountAsync();
        var result = await new HoldReservationCommandHandler(db, new HoldReservationCommandValidator()).HandleAsync(
            new HoldReservationCommand(Guid.NewGuid(), Guid.NewGuid(), [seatId, seatId]), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.DuplicateSeats.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Reservations.CountAsync());
    }

    [Fact]
    public async Task Fails_when_one_or_more_seats_are_unavailable()
    {
        var eventId = Guid.NewGuid();
        var unavailableSeatId = Guid.NewGuid();
        await SeedActiveHoldAsync(eventId, [unavailableSeatId]);

        await using var db = fixture.CreateDbContext();
        var before = await db.Reservations.CountAsync();
        var result = await new HoldReservationCommandHandler(db, new HoldReservationCommandValidator()).HandleAsync(
            new HoldReservationCommand(Guid.NewGuid(), eventId,
                [Guid.NewGuid(), unavailableSeatId]), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.SeatsUnavailable.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Reservations.CountAsync());
    }

    [Fact]
    public async Task Two_holds_on_same_seat_only_one_succeeds()
    {
        var eventId = Guid.NewGuid();
        var seatId = Guid.NewGuid();
        var command = new HoldReservationCommand(Guid.NewGuid(), eventId, [seatId]);

        await using var db1 = fixture.CreateDbContext();
        await using var db2 = fixture.CreateDbContext();
        var handler1 = new HoldReservationCommandHandler(db1, new HoldReservationCommandValidator());
        var handler2 = new HoldReservationCommandHandler(db2, new HoldReservationCommandValidator());

        var results = await Task.WhenAll(
            handler1.HandleAsync(command, CancellationToken.None),
            handler2.HandleAsync(command, CancellationToken.None));

        Assert.Equal(1, results.Count(result => result.IsSuccess));
        Assert.Equal(1, results.Count(result => result.IsFailure));
        Assert.Contains(results, result => result.IsFailure &&
                                           result.Error!.Code == ReservationErrors.SeatsUnavailable.Code);

        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(1, await verifyDb.Reservations.CountAsync());
        Assert.Equal(1, await verifyDb.Reservations
            .SelectMany(r => r.Seats)
            .CountAsync(seat => seat.EventId == eventId && seat.SeatId == seatId && seat.IsActive));
    }

    private async Task<Guid> SeedActiveHoldAsync(Guid eventId, IReadOnlyCollection<Guid> seatIds)
    {
        var held = Reservation.Hold(Guid.NewGuid(), eventId, seatIds, new HashSet<Guid>(), DateTime.UtcNow);
        Assert.True(held.IsSuccess);

        await using var db = fixture.CreateDbContext();
        db.Reservations.Add(held.Value);
        await db.SaveChangesAsync();
        return held.Value.Id;
    }
}
