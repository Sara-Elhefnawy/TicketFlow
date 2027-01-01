using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Application.Features.Reservations.Commands.Expire;
using TicketFlow.Reservations.Domain;
using TicketFlow.Reservations.Domain.Enums;
using Xunit;

namespace TicketFlow.Reservations.IntegrationTests;

public sealed class ExpireReservationTests(ReservationsDatabaseFixture fixture) : IClassFixture<ReservationsDatabaseFixture>
{
    [Fact]
    public async Task Expires_active_reservation_at_deadline_and_releases_seats()
    {
        var reservationId = await SeedAsync(ReservationStatus.Active);

        await using (var db = fixture.CreateDbContext())
        {
            var reservation = await db.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
            db.Entry(reservation).Property("ExpiresAtUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        await using var verifyDb = fixture.CreateDbContext();
        var result = await new ExpireReservationCommandHandler(verifyDb, new ExpireReservationCommandValidator()).Handle(
            new ExpireReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var assertDb = fixture.CreateDbContext();
        var saved = await assertDb.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
        Assert.Equal(ReservationStatus.Expired, saved.Status);
        Assert.All(saved.Seats, seat => Assert.False(seat.IsActive));
    }

    [Fact]
    public async Task Fails_when_reservation_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new ExpireReservationCommandHandler(db, new ExpireReservationCommandValidator()).Handle(
            new ExpireReservationCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationNotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_reservation_has_not_reached_expiry()
    {
        var reservationId = await SeedAsync(ReservationStatus.Active);

        await using var db = fixture.CreateDbContext();
        var result = await new ExpireReservationCommandHandler(db, new ExpireReservationCommandValidator()).Handle(
            new ExpireReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationNotExpiredYet.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
        Assert.Equal(ReservationStatus.Active, saved.Status);
        Assert.All(saved.Seats, seat => Assert.True(seat.IsActive));
    }

    [Fact]
    public async Task Expire_is_successful_no_op_for_completed_reservation()
    {
        var reservationId = await SeedAsync(ReservationStatus.Completed);
        await AssertNoOpAsync(reservationId, ReservationStatus.Completed, true);
    }

    [Fact]
    public async Task Expire_is_successful_no_op_for_already_expired_reservation()
    {
        var reservationId = await SeedAsync(ReservationStatus.Expired);
        await AssertNoOpAsync(reservationId, ReservationStatus.Expired, false);
    }

    private async Task AssertNoOpAsync(Guid reservationId, ReservationStatus status, bool seatsActive)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new ExpireReservationCommandHandler(db, new ExpireReservationCommandValidator()).Handle(
            new ExpireReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
        Assert.Equal(status, saved.Status);
        Assert.All(saved.Seats, seat => Assert.Equal(seatsActive, seat.IsActive));
    }

    private async Task<Guid> SeedAsync(ReservationStatus status)
    {
        var held = Reservation.Hold(
            Guid.NewGuid(), Guid.NewGuid(), [Guid.NewGuid()], new HashSet<Guid>(), DateTime.UtcNow);
        Assert.True(held.IsSuccess);
        var reservation = held.Value;

        if (status == ReservationStatus.Completed)
            Assert.True(reservation.Complete(DateTime.UtcNow).IsSuccess);
        if (status == ReservationStatus.Expired)
            Assert.True(reservation.Expire(DateTime.UtcNow.AddMinutes(11)).IsSuccess);

        await using var db = fixture.CreateDbContext();
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();
        return reservation.Id;
    }
}
